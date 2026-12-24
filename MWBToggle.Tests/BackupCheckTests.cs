namespace MWBToggle.Tests;

[TestClass]
public class BackupCheckTests
{
    // Unlikely to be bound by anything on a dev machine.
    private const string Combo = "#^!+F11";

    [TestMethod]
    public void TakenHotkey_RegistersOnceReleased()
    {
        var owner = new GlobalHotkey(Combo, () => { });
        Assert.IsTrue(owner.IsRegistered);
        using var ours = new GlobalHotkey(Combo, () => { });

        Assert.IsFalse(ours.IsRegistered);
        Assert.IsFalse(ours.TryRegister());

        owner.Dispose();
        Assert.IsTrue(ours.TryRegister());
        Assert.IsTrue(ours.IsRegistered);
    }

    [TestMethod]
    public void InvalidHotkey_NeverRegisters()
    {
        using var hotkey = new GlobalHotkey("^!nonsense", () => { });
        Assert.IsFalse(hotkey.TryRegister());
    }

    [TestMethod]
    public void Stamp_ChangesWhenFileAppearsIsReplacedOrVanishes()
    {
        string dir = Directory.CreateTempSubdirectory("mwbtoggle-test").FullName;
        try
        {
            string path = Path.Combine(dir, "settings.json");
            var missing = MWBToggleApp.ReadStamp(path);

            File.WriteAllText(path, "true ");
            File.SetLastWriteTimeUtc(path, new DateTime(2026, 1, 1, 0, 0, 0, DateTimeKind.Utc));
            var first = MWBToggleApp.ReadStamp(path);
            Assert.AreNotEqual(missing, first);
            Assert.AreEqual(first, MWBToggleApp.ReadStamp(path));

            string temp = path + ".tmp";
            File.WriteAllText(temp, "false");
            File.Move(temp, path, overwrite: true);
            Assert.AreNotEqual(first, MWBToggleApp.ReadStamp(path));

            File.Delete(path);
            Assert.AreEqual(missing, MWBToggleApp.ReadStamp(path));
        }
        finally { Directory.Delete(dir, recursive: true); }
    }
}
