using Mc.Incentive.Service.ContractModel.DTO.V1.Order;
using Shouldly;
using Xunit;

namespace Mc.Incentive.Service.ContractModel.Tests.Order.Param
{
    public class SubmitOrderParamTest
    {
        [Fact]
        public void Constructor_SetDefaultValue_ForAllParams()
        {
            var param = new SubmitOrderParam();
            param.IBRID.ShouldBe(0);
            param.UserID.ShouldBe(0);
            param.IARID.ShouldBe(0);
            ((int)param.DataSource).ShouldBe(0);
            param.SendIARCount.ShouldBe(0);
            param.SmallTicketIDList.ShouldBeNull();
            param.MallID.ShouldBe(0);
            param.Header.ShouldNotBeNull();
            // TODO: 不需要默认设置token的吗？
            param.Header.Token.ShouldBeNullOrEmpty();

            param.IsValid().ShouldBeFalse();
        }

        [Fact]
        public void IsValid_ShouldValid_WhenValidParams()
        {
            var param = new SubmitOrderParam();

            param.IBRID = 1;
            param.IARID = 1;
            param.UserID = 1;
            param.MallID = 1;
            param.IsValid().ShouldBeTrue();

            param.IBRID = int.MaxValue;
            param.IARID = int.MaxValue;
            param.UserID = int.MaxValue;
            param.MallID = int.MaxValue;
            param.IsValid().ShouldBeTrue();
        }
    }
}