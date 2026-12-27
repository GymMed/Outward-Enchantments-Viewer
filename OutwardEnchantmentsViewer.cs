using BepInEx;
using BepInEx.Logging;
using HarmonyLib;
using OutwardEnchantmentsViewer.BepInEx.Configs;
using OutwardEnchantmentsViewer.Events;

namespace OutwardEnchantmentsViewer
{
    [BepInPlugin(GUID, NAME, VERSION)]
    [BepInDependency("gymmed.outward_enchantment_filter_fix", BepInDependency.DependencyFlags.SoftDependency)]
    [BepInDependency("gymmed.outward_inventory_scroll_fix", BepInDependency.DependencyFlags.SoftDependency)]
    [BepInDependency("gymmed.outward_mods_communicator", BepInDependency.DependencyFlags.SoftDependency)]
    [BepInDependency("com.sinai.SideLoader", BepInDependency.DependencyFlags.SoftDependency)]
    public class OutwardEnchantmentsViewer : BaseUnityPlugin
    {
        public const string GUID = "gymmed.outward_enchantments_viewer";
        public const string NAME = "Outward Enchantments Viewer";
        public const string VERSION = "2.0.0";
        public const string EVENT_BUS_ALL_GUID = GUID + "_*";
        public const string PREFIX = "[GymMed-Enchantments-Viewer]";

        public static ManualLogSource Log { get; private set; }
        public static OutwardEnchantmentsViewer Instance { get; private set; }
        public static EnchantmentsViewerConfig ConfigSettings { get; private set; }

        internal void Awake()
        {
            Instance = this;
            Log = Logger;
            Log.LogMessage($"Hello world from {NAME} {VERSION}!");

            ConfigSettings = new EnchantmentsViewerConfig();
            ConfigSettings.Bind(Config);

            new Harmony(GUID).PatchAll();

            EventBusRegister.RegisterEvents();
            EventBusSubscriber.AddSubscribers();
        }
    }
}
