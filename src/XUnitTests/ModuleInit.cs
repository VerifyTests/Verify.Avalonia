public static class ModuleInit
{
    [ModuleInitializer]
    public static void InitOther()
    {
        VerifierSettings.AddExtraSettings(_ => _.OmitTrailingIndentSpace = true);
        VerifierSettings.UseSsimForPng();
        VerifierSettings.InitializePlugins();
    }
}
