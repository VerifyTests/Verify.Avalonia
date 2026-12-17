public static class ModuleInit
{
    #region EnableIncludeThemeVariant

    [ModuleInitializer]
    public static void Init()
    {
        VerifyAvalonia.IncludeThemeVariant();
        VerifierSettings.InitializePlugins();
    }

    #endregion

    [ModuleInitializer]
    public static void InitOther() =>
        VerifierSettings.AddExtraSettings(_ => _.OmitTrailingIndentSpace = true);
}