using BepInEx.Configuration;

namespace OutwardEnchantmentsViewer.BepInEx.Configs
{
    public interface IConfigOption
    {
        string Section { get; }
        string Key { get; }
        void Bind(ConfigFile config);
    }

    public abstract class ConfigOption<T> : IConfigOption
    {
        public abstract string Section { get; }
        public abstract string Key { get; }
        public abstract T DefaultValue { get; }
        public abstract string Description { get; }

        public ConfigEntry<T> Entry { get; private set; }
        public T Value => Entry != null ? Entry.Value : DefaultValue;

        public void Bind(ConfigFile config)
        {
            Entry = config.Bind(Section, Key, DefaultValue, Description);
        }
    }
}
