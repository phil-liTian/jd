using Mc.Incentive.Service.ContractModel.DTO.V1.Rule;
using Shouldly;
using Xunit;

namespace Mc.Incentive.Service.ContractModel.Tests
{
    public class JoinYeTaiModelTest
    {
        [Fact]
        public void Constructor_SetDefaultValue_ForAllParams()
        {
            var param = new JoinYeTaiEntity();
            param.ID.ShouldBe(0);
            param.Name.ShouldBeNullOrEmpty();
        }
    }
}