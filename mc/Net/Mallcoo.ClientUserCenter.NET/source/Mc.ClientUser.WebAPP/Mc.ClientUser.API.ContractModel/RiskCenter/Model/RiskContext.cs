using System.Collections.Generic;

namespace Mc.ClientUser.API.ContractModel.RiskCenter.Model;

public class RiskVerifyModeItem
{
    public string businessScene { get; set; }
    public int verifyMode { get; set; }
}

public class RiskContext
{
    public long mallId { get; set; }

    public string mobile { get; set; }

    public string businessId { get; set; }

    public bool riskPassed { get; set; }

    public bool needVerify { get; set; }

    public Dictionary<string, RiskVerifyModeItem> verifyModeDic { get; set; }

    public int riskLevel { get; set; }

    public int? GetVerifyMode(string businessScene)
    {
        if (verifyModeDic == null || !verifyModeDic.ContainsKey(businessScene))
            return null;
        return verifyModeDic[businessScene]?.verifyMode;
    }

    public void PutVerifyMode(string businessScene, int verifyMode)
    {
        verifyModeDic ??= new Dictionary<string, RiskVerifyModeItem>();
        verifyModeDic[businessScene] = new RiskVerifyModeItem
        {
            businessScene = businessScene,
            verifyMode = verifyMode
        };
    }
}
