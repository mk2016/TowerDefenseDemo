namespace USDK.Unity.Editor
{
    public class ProductionVersion
    {
        private readonly string version;
        private readonly string buildId;
        
        public ProductionVersion(string version, string buildId)
        {
            this.version = version;
            this.buildId = buildId;
        }

        public bool IsPreRelease()
        {
            return version.Contains("alpha") || version.Contains("beta");
        }
        
        public string GenerateVersion()
        {
            return IsPreRelease() ? GenerateVersionForPreRelease() : GenerateVersionForRelease();
        }

        private string GenerateVersionForPreRelease()
        {
            var ret = version + "+" + buildId;
            return ret;
        }

        private string GenerateVersionForRelease()
        {
            var temp = version;
            var split = temp.Split('-');
            foreach (var t in split)
            {
                if (t.Contains("su"))
                {
                    var su = t.Replace(".", "");
                    temp = temp.Replace(t, su);
                    break;
                }
            }

            var ret = temp.Replace("-", ".") + "." + buildId;
            return ret;
        }
    }
}