using Mc.Incentive.Service.ContractModel.DTO.V1.Rule;
using Shouldly;
using Xunit;

namespace Mc.Incentive.Service.ContractModel.Tests
{
    public class GetMeetConditionByIBRIDParamTest
    {
        
        [Fact]
        public void Constructor_SetDefaultValue_ForAllParams()
        {
            var param = new GetMeetConditionByIBRIDParam();
            param.UserID.ShouldBe(0);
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
            var param = new GetMeetConditionByIBRIDParam();
            
            param.MallID = 1;
            param.UserID = 1;
            param.IBRID = 1;
            param.IsValid().ShouldBeTrue();

            param.MallID = int.MaxValue;
            param.UserID = int.MaxValue;
            param.IBRID = int.MaxValue;
            param.IsValid().ShouldBeTrue();
        }
        
        [Fact]
        public void IsValid_ShouldInvalid_WhenInvalidParams()
        {
            var param = new GetMeetConditionByIBRIDParam();
            param.IsValid().ShouldBeFalse();
            
            param.MallID = -1;
            param.UserID = -1;
            param.IBRID = -1;
            param.IsValid().ShouldBeFalse();

            param.MallID = int.MinValue;
            param.UserID = int.MinValue;
            param.IBRID = int.MinValue;
            param.IsValid().ShouldBeFalse();
        }
    }
}