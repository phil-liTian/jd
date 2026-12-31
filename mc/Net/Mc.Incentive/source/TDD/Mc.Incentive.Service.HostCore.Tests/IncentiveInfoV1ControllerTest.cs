using System.Threading.Tasks;
using Mc.Incentive.Service.Code;
using Mc.Incentive.Service.ContractModel.DTO.V1.Rule;
using Mc.Incentive.Service.HostCore.Area.IncentiveInfo.V1;
using Shouldly;
using Xunit;

namespace Mc.Incentive.Service.HostCore.Tests
{
    public class IncentiveInfoV1ControllerTest
    {
        [Fact]
        public async Task GetList_ShouldGetParamsError_WhenDefaultParams()
        {
            var controller = new IncentiveInfoV1Controller();
            controller.ShouldNotBeNull();
            
            var controllerResult = await controller.GetList(new GetIncentiveBaseListParam());
            controllerResult.ShouldNotBeNull();
            controllerResult.Code.ShouldBe(ServiceCode.ParamsError);
            controllerResult.Message.ShouldBe(ServiceCode.ParamsError.Desc());
            controllerResult.Data.ShouldBeNull();
        }
        
        [Fact]
        public async Task GetIncentiveBaseInfoByID_ShouldGetParamsError_WhenDefaultParams()
        {
            var controller = new IncentiveInfoV1Controller();
            controller.ShouldNotBeNull();
            
            var controllerResult = await controller.GetIncentiveBaseInfoByID(new GetIncentiveBaseInfoByIDParam());
            controllerResult.ShouldNotBeNull();
            controllerResult.Code.ShouldBe(ServiceCode.ParamsError);
            controllerResult.Message.ShouldBe(ServiceCode.ParamsError.Desc());
            controllerResult.Data.ShouldBeNull();
        }
        
        [Fact]
        public async Task GetMeetConditionByIBRID_ShouldGetParamsError_WhenDefaultParams()
        {
            var controller = new IncentiveInfoV1Controller();
            controller.ShouldNotBeNull();
            
            var controllerResult = await controller.GetMeetConditionByIBRID(new GetMeetConditionByIBRIDParam());
            controllerResult.ShouldNotBeNull();
            controllerResult.Code.ShouldBe(ServiceCode.ParamsError);
            controllerResult.Message.ShouldBe(ServiceCode.ParamsError.Desc());
            controllerResult.Data.ShouldBeNull();
        }
    }
}