using ShoppingMall.Entity;
using ShoppingMall.Repository;
using ShoppingMall.Task.Repository;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Data.Entity;
using ShoppingMall.Enum;

namespace ShoppingMall.Task.ExpressService
{
    public class ExpressService
    {
        private ExpressRepository expressRepository;
        public ExpressService()
        {
            this.expressRepository = new ExpressRepository();
        }

        public List<Express> GetSubscribes()
        {
            return expressRepository.GetSubscribes();
        }

        /// <summary>
        /// 订阅成功
        /// </summary>
        /// <param name="express"></param>
        public void Success(Express express)
        {
            this.expressRepository.Success(express);
        }

        /// <summary>
        /// 订阅失败 仅仅记录预期异常记录 非预期保存文本日志
        /// </summary>
        /// <param name="express"></param>
        /// <param name="ex"></param>
        public void Fail(Express express, Exception ex)
        {
            ExpressCheckStatus status = ExpressCheckStatus.Successed;
            if (ex.Message.StartsWith("500"))
            {
                status = ExpressCheckStatus.InterfaceException;
            }
            if (ex.Message.StartsWith("600"))
            {
                status = ExpressCheckStatus.ErrorKey;
            }
            if (ex.Message.StartsWith("700"))
            {
                status = ExpressCheckStatus.ErrorSubscribeData;
            }
            if (ex.Message.StartsWith("701"))
            {
                status = ExpressCheckStatus.ErrorExpressCompany;
            }
            if (status != ExpressCheckStatus.Successed)
            {
                this.expressRepository.Fail(express, status);
            }
            else
            {
                this.expressRepository.Fail(express);
            }
        }
    }
}
