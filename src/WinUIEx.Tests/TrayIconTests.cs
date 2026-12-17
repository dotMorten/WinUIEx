using Microsoft.UI;
using System;
using System.IO;
using System.Reflection;
using System.Runtime.InteropServices;

namespace WinUIUnitTests
{
    [TestClass]
    [TestCategory(nameof(WinUIEx.TrayIcon))]
    public class TrayIconTests
    {
        private const string TestSvg =
            @"<svg xmlns=""http://www.w3.org/2000/svg"" width=""128"" height=""128"" viewBox=""0 0 128 128"">
                <rect width=""128"" height=""128"" rx=""16"" fill=""#0F6CBD"" />
                <circle cx=""64"" cy=""64"" r=""32"" fill=""#FFFFFF"" />
              </svg>";

        [TestMethod]
        public async Task GuidConstructors_RejectEmptyGuid()
        {
            await UITestHelper.RunUITest(_ =>
            {
                Assert.ThrowsException<ArgumentException>(() => new TrayIcon(Guid.Empty, new IconId(0), "test"));
                Assert.ThrowsException<ArgumentException>(() => new TrayIcon(Guid.Empty, @"TestAssets\OKIcon.ico", "test"));
                return Task.CompletedTask;
            });
        }

        [TestMethod]
        public async Task RegistrationChanged_ReportsOnlyTransitionsIncludingDisposal()
        {
            await UITestHelper.RunUITest(_ =>
            {
                using var icon = new TrayIcon(42, new IconId(0), "test");
                var changes = new System.Collections.Generic.List<(bool Visible, bool Registered)>();
                icon.IsRegisteredChanged += (sender, args) => changes.Add((sender.IsVisible, sender.IsRegistered));

                Assert.IsFalse(icon.IsRegistered);
                icon.IsVisible = true;
                icon.IsVisible = true;
                icon.IsVisible = false;
                icon.IsVisible = false;
                icon.IsVisible = true;
                icon.Dispose();

                CollectionAssert.AreEqual(new[] { (true, true), (false, false), (true, true), (false, false) }, changes);
                return Task.CompletedTask;
            });
        }

        [TestMethod]
        public async Task FailedRegistration_PreservesVisibilityRequestAndAllowsRetry()
        {
            await UITestHelper.RunUITest(_ =>
            {
                Guid guid = Guid.NewGuid();
                using var owner = new TrayIcon(guid, new IconId(0), "owner");
                using var other = new TrayIcon(guid, new IconId(0), "other");
                int changes = 0;
                other.IsRegisteredChanged += (sender, args) => changes++;

                owner.IsVisible = true;
                Assert.IsTrue(owner.IsRegistered);
                other.IsVisible = true;
                SendTaskbarCreated(other);
                Assert.IsTrue(other.IsVisible);
                Assert.IsFalse(other.IsRegistered);
                Assert.AreEqual(0, changes);
                Assert.AreEqual(0, GetIconRectResult(guid));

                owner.IsVisible = false;
                other.IsVisible = true;
                Assert.IsTrue(other.IsRegistered);
                Assert.AreEqual(1, changes);
                return Task.CompletedTask;
            });
        }

        [TestMethod]
        public async Task TaskbarCreated_DoesNotAdoptGuidClaimedOnNewTaskbar()
        {
            await UITestHelper.RunUITest(_ =>
            {
                Guid guid = Guid.NewGuid();
                using var original = new TrayIcon(guid, new IconId(0), "original");
                using var replacement = new TrayIcon(guid, new IconId(0), "replacement");
                original.IsVisible = true;
                Assert.IsTrue(original.IsRegistered);
                SimulateShellRemoval(original);
                typeof(TrayIcon).GetField("_registeredTaskbar", BindingFlags.Instance | BindingFlags.NonPublic)
                    .SetValue(original, null);
                replacement.IsVisible = true;
                Assert.IsTrue(replacement.IsRegistered);

                int changes = 0;
                original.IsRegisteredChanged += (sender, args) => changes++;
                SendTaskbarCreated(original);
                Assert.IsTrue(original.IsVisible);
                Assert.IsFalse(original.IsRegistered);
                Assert.AreEqual(1, changes);
                original.Dispose();
                Assert.AreEqual(0, GetIconRectResult(guid));
                return Task.CompletedTask;
            });
        }

        [TestMethod]
        [DataRow(true, true)]
        [DataRow(true, false)]
        [DataRow(false, true)]
        [DataRow(false, false)]
        public async Task TaskbarCreated_PreservesOrRestoresRegistration(bool useGuid, bool removeFirst)
        {
            await UITestHelper.RunUITest(_ =>
            {
                Guid guid = useGuid ? Guid.NewGuid() : Guid.Empty;
                using var icon = useGuid ? new TrayIcon(guid, new IconId(0), "test") : new TrayIcon(42, new IconId(0), "test");
                nint handle = GetIconWindowHandle(icon);
                icon.IsVisible = true;
                Assert.IsTrue(icon.IsRegistered);
                int changes = 0;
                icon.IsRegisteredChanged += (sender, args) => changes++;

                if (removeFirst)
                {
                    SimulateShellRemoval(icon);
                    Assert.AreNotEqual(0, GetIconRectResult(guid, handle, icon.TrayIconId));
                }
                SendTaskbarCreated(icon);
                SendTaskbarCreated(icon);
                Assert.IsTrue(icon.IsRegistered);
                Assert.AreEqual(0, changes);
                Assert.AreEqual(0, GetIconRectResult(guid, handle, icon.TrayIconId));

                icon.Dispose();
                Assert.AreEqual(1, changes);
                Assert.AreNotEqual(0, GetIconRectResult(guid, handle, icon.TrayIconId));
                return Task.CompletedTask;
            });
        }

        [TestMethod]
        public async Task GuidIcons_KeepDistinctIdentitiesAcrossUpdatesAndVisibilityChanges()
        {
            await UITestHelper.RunUITest(_ =>
            {
                Guid firstGuid = Guid.NewGuid();
                Guid secondGuid = Guid.NewGuid();
                using var first = new TrayIcon(firstGuid, @"TestAssets\OKIcon.ico", "first");
                using var second = new TrayIcon(secondGuid, new IconId(0), "second");
                first.IsVisible = true;
                second.IsVisible = true;
                Assert.AreEqual(0, GetIconRectResult(firstGuid));
                Assert.AreEqual(0, GetIconRectResult(secondGuid));

                first.Tooltip = "updated";
                first.SetIcon(@"TestAssets\InfoIcon.svg");
                Assert.AreEqual(0, GetIconRectResult(firstGuid));
                first.IsVisible = false;
                Assert.AreNotEqual(0, GetIconRectResult(firstGuid));
                Assert.AreEqual(0, GetIconRectResult(secondGuid));

                first.IsVisible = true;
                Assert.AreEqual(0, GetIconRectResult(firstGuid));
                first.Dispose();
                Assert.AreNotEqual(0, GetIconRectResult(firstGuid));
                Assert.AreEqual(0, GetIconRectResult(secondGuid));
                return Task.CompletedTask;
            });
        }

        [TestMethod]
        [DataRow(0x0400)] // NIN_SELECT
        [DataRow(0x0401)] // NIN_KEYSELECT
        public async Task SelectionCallback_RaisesSelectedOnce(int notification)
        {
            await UITestHelper.RunUITest(_ =>
            {
                using var icon = new TrayIcon(42, new IconId(0), "test");
                int selections = 0;
                icon.Selected += (sender, args) => selections++;

                SendMessage(GetIconWindowHandle(icon), 0x8765, 0, (nint)((icon.TrayIconId << 16) | (uint)notification));
                Assert.AreEqual(1, selections);
                return Task.CompletedTask;
            });
        }

        [TestMethod]
        public async Task GuidIcon_ContextMenuCallbackLocatesFlyoutByGuid()
        {
            await UITestHelper.RunUITest(async _ =>
            {
                using var icon = new TrayIcon(Guid.NewGuid(), new IconId(0), "test");
                var window = (Window)typeof(TrayIcon).GetField("_window", BindingFlags.Instance | BindingFlags.NonPublic).GetValue(icon);
                window.Activate();
                await window.Content.LoadAsync();
                window.Hide();
                var flyout = new Microsoft.UI.Xaml.Controls.Flyout
                {
                    Content = new Microsoft.UI.Xaml.Controls.TextBlock { Text = "test" }
                };
                bool callbackReceived = false;
                icon.ContextMenu += (sender, args) =>
                {
                    callbackReceived = true;
                    args.Flyout = flyout;
                };
                icon.IsVisible = true;
                // Version-4 callbacks encode the numeric ID in HIWORD(lParam), even for GUID icons.
                SendMessage(GetIconWindowHandle(icon), 0x8765, 0, (nint)((icon.TrayIconId << 16) | 0x007B));
                Assert.IsTrue(callbackReceived);
                Assert.AreSame(flyout, typeof(TrayIcon).GetField("_currentFlyout", BindingFlags.Instance | BindingFlags.NonPublic).GetValue(icon));
                icon.CloseFlyout();
            });
        }

        [TestMethod]
        public async Task NumericConstructors_PreserveLegacyIdentity()
        {
            await UITestHelper.RunUITest(_ =>
            {
                using var first = new TrayIcon(42, new IconId(0), "first");
                using var second = new TrayIcon(43, @"TestAssets\OKIcon.ico", "second");
                foreach (var icon in new[] { first, second })
                {
                    Assert.IsNull(icon.TrayIconGuid);
                    icon.IsVisible = true;
                    Assert.AreEqual(0, GetIconRectResult(Guid.Empty, GetIconWindowHandle(icon), icon.TrayIconId));
                    icon.IsVisible = false;
                    Assert.AreNotEqual(0, GetIconRectResult(Guid.Empty, GetIconWindowHandle(icon), icon.TrayIconId));
                }
                return Task.CompletedTask;
            });
        }

        [TestMethod]
        public async Task WindowTrayIcons_UseIndependentNumericIdentities()
        {
            await UITestHelper.RunWindowTest(window =>
            {
                var manager = WindowManager.Get(window);
                var secondWindow = new Window();
                var second = WindowManager.Get(secondWindow);
                try
                {
                    manager.IsVisibleInTray = true;
                    var first = GetWindowIcon(manager);
                    Assert.IsNull(first.TrayIconGuid);
                    second.IsVisibleInTray = true;
                    var other = GetWindowIcon(second);
                    Assert.IsNull(other.TrayIconGuid);
                    Assert.AreEqual(0, GetIconRectResult(Guid.Empty, GetIconWindowHandle(other), other.TrayIconId));
                    second.IsVisibleInTray = false;
                    Assert.AreEqual(0, GetIconRectResult(Guid.Empty, GetIconWindowHandle(first), first.TrayIconId));
                }
                finally
                {
                    secondWindow.Close();
                    manager.IsVisibleInTray = false;
                }
            });
        }

        [TestMethod]
        public async Task SetIcon_LoadsIcoFile()
        {
            string iconPath = CreateTempIco(".ico");
            try
            {
                await RunSetIconTest(iconPath);
            }
            finally
            {
                File.Delete(iconPath);
            }
        }

        [TestMethod]
        public async Task SetIcon_LoadsSvgFile()
        {
            string iconPath = CreateTempSvg(".svg");
            try
            {
                await RunSetIconTest(iconPath);
            }
            finally
            {
                File.Delete(iconPath);
            }
        }

        [TestMethod]
        public async Task SetIcon_LoadsRelativeIcoFile()
        {
            await RunSetIconTest(@"TestAssets\OKIcon.ico");
        }

        [TestMethod]
        public async Task SetIcon_LoadsRelativeSvgFile()
        {
            await RunSetIconTest(@"TestAssets\InfoIcon.svg");
        }

        [TestMethod]
        public async Task SetIcon_DetectsIcoFileFromHeaderWhenExtensionIsUnknown()
        {
            string iconPath = CreateTempIco(".bin");
            try
            {
                await RunSetIconTest(iconPath);
            }
            finally
            {
                File.Delete(iconPath);
            }
        }

        [TestMethod]
        public async Task SetIcon_DetectsSvgFileFromContentWhenExtensionIsUnknown()
        {
            string iconPath = CreateTempSvg(".bin");
            try
            {
                await RunSetIconTest(iconPath);
            }
            finally
            {
                File.Delete(iconPath);
            }
        }

        private static async Task RunSetIconTest(string iconPath)
        {
            await UITestHelper.RunUITest(_ =>
            {
                using var trayIcon = new WinUIEx.TrayIcon(Guid.NewGuid(), new IconId(0), "test");
                trayIcon.SetIcon(iconPath);
                trayIcon.IsVisible = true;
                trayIcon.IsVisible = false;
                return Task.CompletedTask;
            });
        }

        private static TrayIcon GetWindowIcon(WindowManager manager) =>
            (TrayIcon)typeof(WindowManager).GetField("_trayIcon", BindingFlags.Instance | BindingFlags.NonPublic).GetValue(manager);

        private static void SimulateShellRemoval(TrayIcon icon)
        {
            // Remove only the Shell registration, leaving the app's last known state intact.
            typeof(TrayIcon).GetMethod("RemoveFromTray", BindingFlags.Instance | BindingFlags.NonPublic)
                .Invoke(icon, new object[] { icon.TrayIconId });
        }

        private static void SendTaskbarCreated(TrayIcon icon)
        {
            uint message = (uint)typeof(TrayIcon).GetField("WM_TASKBARCREATED", BindingFlags.Static | BindingFlags.NonPublic).GetValue(null);
            Assert.AreNotEqual(0u, message);
            SendMessage(GetIconWindowHandle(icon), message, 0, 0);
        }

        private static nint GetIconWindowHandle(TrayIcon icon) =>
            (nint)typeof(TrayIcon).GetField("_windowHandle", BindingFlags.Instance | BindingFlags.NonPublic).GetValue(icon);

        private static int GetIconRectResult(Guid guid, nint windowHandle = 0, uint iconId = 0)
        {
            var identifier = new NotifyIconIdentifier
            {
                Size = (uint)Marshal.SizeOf<NotifyIconIdentifier>(),
                WindowHandle = windowHandle,
                IconId = iconId,
                Guid = guid
            };
            return Shell_NotifyIconGetRect(ref identifier, out _);
        }

        [StructLayout(LayoutKind.Sequential)]
        private struct NotifyIconIdentifier
        {
            public uint Size;
            public nint WindowHandle;
            public uint IconId;
            public Guid Guid;
        }

        [DllImport("shell32.dll", ExactSpelling = true)]
        private static extern int Shell_NotifyIconGetRect(ref NotifyIconIdentifier identifier, out Windows.Graphics.RectInt32 rect);

        [DllImport("user32.dll", EntryPoint = "SendMessageW", ExactSpelling = true)]
        private static extern nint SendMessage(nint windowHandle, uint message, nuint wParam, nint lParam);

        private static string CreateTempSvg(string extension)
        {
            string path = Path.Combine(Path.GetTempPath(), $"{Guid.NewGuid():N}{extension}");
            File.WriteAllText(path, TestSvg);
            return path;
        }

        private static string CreateTempIco(string extension)
        {
            string path = Path.Combine(Path.GetTempPath(), $"{Guid.NewGuid():N}{extension}");
            File.WriteAllBytes(path, CreateIcoBytes());
            return path;
        }

        private static byte[] CreateIcoBytes()
        {
            const int width = 16;
            const int height = 16;
            const int bytesPerPixel = 4;
            int xorMaskSize = width * height * bytesPerPixel;
            int andMaskStride = 4;
            int andMaskSize = andMaskStride * height;
            int imageSize = 40 + xorMaskSize + andMaskSize;

            using MemoryStream stream = new MemoryStream();
            using BinaryWriter writer = new BinaryWriter(stream);

            writer.Write((ushort)0);
            writer.Write((ushort)1);
            writer.Write((ushort)1);

            writer.Write((byte)width);
            writer.Write((byte)height);
            writer.Write((byte)0);
            writer.Write((byte)0);
            writer.Write((ushort)1);
            writer.Write((ushort)32);
            writer.Write(imageSize);
            writer.Write(6 + 16);

            writer.Write(40);
            writer.Write(width);
            writer.Write(height * 2);
            writer.Write((ushort)1);
            writer.Write((ushort)32);
            writer.Write(0);
            writer.Write(xorMaskSize + andMaskSize);
            writer.Write(0);
            writer.Write(0);
            writer.Write(0);
            writer.Write(0);

            for (int y = 0; y < height; y++)
            {
                for (int x = 0; x < width; x++)
                {
                    writer.Write((byte)0xBD);
                    writer.Write((byte)0x6C);
                    writer.Write((byte)0x0F);
                    writer.Write((byte)0xFF);
                }
            }

            for (int i = 0; i < andMaskSize; i++)
                writer.Write((byte)0x00);

            return stream.ToArray();
        }
    }
}
