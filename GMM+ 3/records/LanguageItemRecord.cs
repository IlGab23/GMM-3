namespace GMM__3.records
{
    public record LanguageItemRecord
    {
        public string Code { get; }
        public string Name { get; }

        public LanguageItemRecord(string code, string name)
        {
            Code = code;
            Name = name;
        }

        public override string ToString() => Name;
    }
}
