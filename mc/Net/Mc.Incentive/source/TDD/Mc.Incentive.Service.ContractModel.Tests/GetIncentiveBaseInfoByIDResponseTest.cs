using Mc.Incentive.Service.Code;
using Mc.Incentive.Service.ContractModel.DTO.V1.Rule;
using Shouldly;
using Xunit;

namespace Mc.Incentive.Service.ContractModel.Tests
{
    public class GetIncentiveBaseInfoByIDResponseTest
    {
        [Fact]
        public void Constructor_SetDefaultValue_ForAllFields()
        {
            var response = new GetIncentiveBaseInfoByIDResponse();
            response.Code.ShouldBe(ServiceCode.Success);
            response.Message.ShouldBe(ServiceCode.Success.Desc());
            response.Data.ShouldBeNull();
        }
    }
}