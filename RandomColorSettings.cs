using BepInEx.Configuration;

namespace OC2RandomColor
{
    public static class RandomColorSettings
    {
        public static ConfigEntry<bool> randomEnabled;
        public static ConfigEntry<bool> randomColorEnabled;
        public static ConfigEntry<bool> randomSkinEnabled;
        public static ConfigEntry<bool> hideFootIndicatorEnabled;

        public static void BindConfig(ConfigFile config)
        {
            if (randomEnabled != null) return;

            randomEnabled = config.Bind("功能开关", "随机位置", false, "每局游戏随机分配玩家位置。");
            randomColorEnabled = config.Bind("功能开关", "随机颜色", false, "每局游戏随机分配玩家颜色。");
            randomSkinEnabled = config.Bind("功能开关", "随机厨师", false, "每局游戏随机分配玩家厨师。");
            hideFootIndicatorEnabled = config.Bind("功能开关", "隐藏玩家脚下光圈", false, "只隐藏自己的，直播不想被看见的可以开这个！");
        }
    }
}
