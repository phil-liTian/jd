using System.Collections.Generic;

namespace Mc.ClientUser.Util.AliPay
{
    public class AliPayFieldChange
    {
        public string Field { get; set; }
        public string FieldLabel { get; set; }
        public string Before { get; set; }
        public string After { get; set; }
    }

    public static class AliPayConfigDiff
    {
        public static List<AliPayFieldChange> Collect(IEnumerable<(string Field, string Label, string Before, string After)> pairs)
        {
            var changes = new List<AliPayFieldChange>();
            if (pairs == null)
            {
                return changes;
            }
            foreach (var pair in pairs)
            {
                if (pair.Before == pair.After)
                {
                    continue;
                }
                changes.Add(new AliPayFieldChange
                {
                    Field = pair.Field,
                    FieldLabel = pair.Label,
                    Before = pair.Before,
                    After = pair.After
                });
            }
            return changes;
        }
    }
}
