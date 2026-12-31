using Mc.Incentive.Service.Code;
using Mc.Incentive.Service.ContractModel.DTO.V1.Order;
using Shouldly;
using Xunit;

namespace Mc.Incentive.Service.ContractModel.Tests.Order.Model
{
    public class ConfirmCheckResponseTest
    {
        [Fact]
        public void Constructor_SetDefaultValue_ForAllFields()
        {
            var response = new ConfirmCheckResponse();
            response.Code.ShouldBe(ServiceCode.Success);
            response.Message.ShouldBe(ServiceCode.Success.Desc());
            response.Data.ShouldBeNull();
        }
    }
}