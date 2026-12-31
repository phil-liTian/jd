using System;
using Mc.Incentive.Service.ContractModel.DTO.V1.Rule;
using Shouldly;
using Xunit;

namespace Mc.Incentive.Service.ContractModel.Tests
{
    public class JoinShopJoinYetaiModelTest
    {
        [Fact]
        public void Constructor_SetDefaultValue_ForAllParams()
        {
            var param = new JoinShopJoinYetaiEntity();
            param.YeTaiName.ShouldBeNullOrEmpty();
            param.ShopNameList.ShouldBeNull();
        }
    }
}