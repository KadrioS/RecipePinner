using System.Collections.Generic;

namespace ValheimRecipePinner
{
    // The half of a pin group that claim arithmetic reads. PinGroupData adds the display data,
    // which needs Unity; this half does not, so GroupClaims can run in the unit-test project.
    public class GroupClaimData
    {
        public string GroupName;
        public List<string> MemberRecipeKeys = new List<string>();
        /// <summary>
        /// Per-member claim counts. Key = recipe key, Value = how many this group claims.
        /// Default 1 per member on group creation. Modified by sub-item +/-.
        /// </summary>
        public Dictionary<string, int> MemberCounts = new Dictionary<string, int>();
    }
}
