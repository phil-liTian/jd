using Mc.Incentive.Service.ContractModel.DTO.V1.Rule;
using Shouldly;
using Xunit;

namespace Mc.Incentive.Service.ContractModel.Tests
{
    public class GetIncentiveBaseListParamTest
    {
        [Fact]
        public void Constructor_SetDefaultValue_ForAllParams()
        {
            var param = new GetIncentiveBaseListParam();
            param.PageIndex.ShouldBe(1);
            param.PageSize.ShouldBe(10);
            param.IncentiveType.ShouldBe(0);
            param.MallID.ShouldBe(0);
            param.Header.ShouldNotBeNull();
            // TODO: 不需要默认设置token的吗？
            param.Header.Token.ShouldBeNullOrEmpty();

            param.IsValid().ShouldBeFalse();
        }

        [Fact]
        public void IsValid_ShouldValid_WhenValidParams()
        {
            var param = new GetIncentiveBaseListParam();
            
            param.MallID = 1;
            param.IsValid().ShouldBeTrue();

            param.MallID = int.MaxValue;
            param.IsValid().ShouldBeTrue();

            param.PageIndex = int.MaxValue;
            param.IsValid().ShouldBeTrue();

            param.PageSize = int.MaxValue;
            param.IsValid().ShouldBeTrue();
        }
        
        [Fact]
        public void IsValid_ShouldInvalid_WhenInvalidParams()
        {
            var param = new GetIncentiveBaseListParam();
            param.IsValid().ShouldBeFalse();
            
            param.MallID = -1;
            param.IsValid().ShouldBeFalse();

            param.MallID = int.MinValue;
            param.IsValid().ShouldBeFalse();

            param.PageIndex = -1;
            param.IsValid().ShouldBeFalse();

            param.PageIndex = int.MinValue;
            param.IsValid().ShouldBeFalse();

            param.PageSize = -1;
            param.IsValid().ShouldBeFalse();

            param.PageSize = int.MinValue;
            param.IsValid().ShouldBeFalse();
        }

        [Fact]
        public void CorrectPageIndex_GetCorrectedValue_WhenInvalidPageIndex()
        {
            var param = new GetIncentiveBaseListParam();
            
            param.PageIndex = 0;
            param.PageIndex.ShouldBe(0);
            param.CorrectPageIndex().PageIndex.ShouldBe(1);

            param.PageIndex = -1;
            param.PageIndex.ShouldBe(-1);
            param.CorrectPageIndex().PageIndex.ShouldBe(1);

            param.PageIndex = int.MinValue;
            param.PageIndex.ShouldBe(int.MinValue);
            param.CorrectPageIndex().PageIndex.ShouldBe(1);
        }
        
        [Fact]
        public void CorrectPageIndex_GetOriginValue_WhenValidPageIndex()
        {
            var param = new GetIncentiveBaseListParam();
            
            param.PageIndex.ShouldBe(1);
            param.CorrectPageIndex().PageIndex.ShouldBe(1);
            
            param.PageIndex = 1;
            param.PageIndex.ShouldBe(1);
            param.CorrectPageIndex().PageIndex.ShouldBe(1);

            param.PageIndex = int.MaxValue;
            param.PageIndex.ShouldBe(int.MaxValue);
            param.CorrectPageIndex().PageIndex.ShouldBe(int.MaxValue);
        }
    }
}