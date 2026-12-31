using Mc.Promotion.Code;
using Mc.Promotion.Entity;
using Mc.Promotion.Repository;
using Mc.Promotion.Service.ContractModel;
using MongoDB.Repository;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.Promotion.Task.Service
{
    /// <summary>
    /// 优惠活动定时任务的Service
    /// </summary>
    public class TestService
    {
        #region 初始化

        /// <summary>
        /// 商场信息-异步仓储
        /// </summary>
        private TestRepo testRepo
        {
            get
            {
                return RepositoryContainer.Resolve<TestRepo>();
            }
        }

        #endregion

        /// <summary>
        /// 测试获取数据
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        public async Task<TestResponse> GetTest(TestRequest request)
        {
            TestResponse response = new TestResponse();
            if (request == null || request.ID <= 0)
            {
                response.Code = CodeEnum.ParamsError.GetValue();
                response.Message = CodeEnum.ParamsError.GetDesc();
                return response;
            }
            response.Data = await testRepo.GeyByID(request.ID);
            return response;
        }

        /// <summary>
        /// 测试添加数据
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        public async Task<ResponseModel> InsertTest(TestRequest request)
        {
            ResponseModel response = null;
            if (request == null || request.ID <= 0)
            {
                response = new ResponseModel();
                response.Code = CodeEnum.ParamsError.GetValue();
                response.Message = CodeEnum.ParamsError.GetDesc();
                return response;
            }

            Test t = new Test()
            {
                TestAge = 1,
                TestName = request.Name,
                TestCList = new List<TestC>() {
                         new TestC() {  Password = "1", UserName=request.Name},
                         new TestC() { Password = "2",UserName = request.Name }
                    }
            };
            await testRepo.Insert(t);
            return response;
        }
    }
}
