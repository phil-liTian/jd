using Mc.Incentive.Service.ContractModel.DTO.V1.Rule;
using Shouldly;
using Xunit;

namespace Mc.Incentive.Service.ContractModel.Tests
{
    public class GetIncentiveBaseInfoByIDParamTest
    {
        [Fact]
        public void Constructor_SetDefaultValue_ForAllParams()
        {
            var param = new GetIncentiveBaseInfoByIDParam();
            param.IBRID.ShouldBe(0);
            param.MallID.ShouldBe(0);
            param.Header.ShouldNotBeNull();
            // TODO: 不需要默认设置token的吗？
            param.Header.Token.ShouldBeNullOrEmpty();

            param.IsValid().ShouldBeFalse();
        }

        [Fact]
        public void IsValid_ShouldValid_WhenValidParams()
        {
            var param = new GetIncentiveBaseInfoByIDParam();

            param.IBRID = 1;
            param.MallID = 1;
            param.IsValid().ShouldBeTrue();

            param.IBRID = int.MaxValue;
            param.MallID = int.MaxValue;
            param.IsValid().ShouldBeTrue();
        }
        
        [Fact]
        public void IsValid_ShouldInvalid_WhenInvalidParams()
        {
            var param = new GetIncentiveBaseInfoByIDParam();
            param.IsValid().ShouldBeFalse();

            param.IBRID = -1;
            param.MallID = -1;
            param.IsValid().ShouldBeFalse();

            param.IBRID = int.MinValue;
            param.MallID = int.MinValue;
            param.IsValid().ShouldBeFalse();
        }

    }
}