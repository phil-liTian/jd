using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace OuterApi.Models
{
    /// <summary>
    /// 提供获取数据方法
    /// </summary>
    public interface IBlueCardRequestParkingModel
    {
        /// <summary>
        /// 获取车场编号
        /// </summary>
        /// <returns></returns>
        string GetParkCode();
        /// <summary>
        /// 出入/场记录数据
        /// </summary>
        /// <returns></returns>
        IEnumerable<IBlueCardRequestParkingRecordDataModel> GetRecord_List();
    }
    /// <summary>
    /// 提供获取数据方法
    /// </summary>
    public interface IBlueCardRequestParkingRecordDataModel
    {
        /// <summary>
        /// 获取车牌
        /// </summary>
        /// <returns></returns>
        string GetPlateNo();
        /// <summary>
        /// 获取入/出场时间
        /// </summary>
        /// <returns></returns>
        string GetTime();
        /// <summary>
        /// 获取车辆入场时在车场生成的唯一ID
        /// </summary>
        /// <returns></returns>
        string GetTradeID();
    }
    /// <summary>
    /// 接收蓝卡接口数据类
    /// </summary>
    public class BlueCardRequestParkingModel : RequestModel
    {

    }
    /// <summary>
    /// 蓝卡入场接口数据
    /// </summary>
    public class BlueCardRequestParkingEnterModel : BlueCardRequestParkingModel, IBlueCardRequestParkingModel, ILogModel
    {
        public string park_number { get; set; }

        public IEnumerable<BlueCardRequestParkingEnterRecordDataModel> record_list { get; set; }

        public string GetLogTitle()
        {
            return "蓝卡车辆入场接口传入数据";
        }

        public string GetParkCode()
        {
            return park_number;
        }

        public IEnumerable<IBlueCardRequestParkingRecordDataModel> GetRecord_List()
        {
            return record_list;
        }
    }
    /// <summary>
    /// 蓝卡入场记录
    /// </summary>
    public class BlueCardRequestParkingEnterRecordDataModel : IBlueCardRequestParkingRecordDataModel
    {
        /// <summary>
        /// 车牌
        /// </summary>
        public string plate_id { get; set; }
        /// <summary>
        /// 无牌车入场时从出票机取票的票号，代替车牌
        /// </summary>
        public string ticket_code { get; set; }
        /// <summary>
        /// 车牌颜色
        /// </summary>
        public string plate_color { get; set; }
        /// <summary>
        /// 入场时间
        /// </summary>
        public string in_time { get; set; }
        /// <summary>
        /// 入口名称
        /// </summary>
        public string in_passage_name { get; set; }
        /// <summary>
        /// 入场图片名
        /// </summary>
        public string in_image { get; set; }
        /// <summary>
        /// 入场时由场库生成的编号，本场库唯一标识
        /// </summary>
        public string record_id { get; set; }

        public string GetPlateNo()
        {
            if (string.IsNullOrEmpty(plate_id))
            {
                return ticket_code;
            }
            return plate_id;
        }

        public string GetTime()
        {
            return in_time;
        }

        public string GetTradeID()
        {
            return record_id;
        }
    }
    /// <summary>
    /// 蓝卡出场接口数据
    /// </summary>
    public class BlueCardRequestParkingExitModel : BlueCardRequestParkingModel, IBlueCardRequestParkingModel, ILogModel
    {
        public string park_number { get; set; }
        public IEnumerable<BlueCardRequestParkingExitRecordDataModel> record_list { get; set; }

        public string GetParkCode()
        {
            return park_number;
        }
        public string GetLogTitle()
        {
            return "蓝卡车辆出场接口传入数据";
        }

        public IEnumerable<IBlueCardRequestParkingRecordDataModel> GetRecord_List()
        {
            return record_list;
        }
    }
    /// <summary>
    /// 蓝卡出场记录
    /// </summary>
    public class BlueCardRequestParkingExitRecordDataModel : IBlueCardRequestParkingRecordDataModel
    {
        /// <summary>
        /// 车牌
        /// </summary>
        public string plate_id { get; set; }
        /// <summary>
        /// 无牌车入场时从出票机取票的票号，代替车牌
        /// </summary>
        public string ticket_code { get; set; }
        /// <summary>
        /// 车牌颜色
        /// </summary>
        public string plate_color { get; set; }
        /// <summary>
        /// 入场时间
        /// </summary>
        public string in_time { get; set; }
        /// <summary>
        /// 出场时间
        /// </summary>
        public string out_time { get; set; }
        /// <summary>
        /// 入口名称
        /// </summary>
        public string in_passage_name { get; set; }
        /// <summary>
        /// 出口名称
        /// </summary>
        public string out_passage_name { get; set; }
        /// <summary>
        /// 入场图片名
        /// </summary>
        public string in_image { get; set; }
        /// <summary>
        /// 出场图片名
        /// </summary>
        public string out_image { get; set; }
        public int charge { get; set; }
        /// <summary>
        /// 入场时由场库生成的编号，本场库唯一标识
        /// </summary>
        public string record_id { get; set; }

        public string GetPlateNo()
        {
            if (string.IsNullOrEmpty(plate_id))
            {
                return ticket_code;
            }
            return plate_id;
        }

        public string GetTime()
        {
            return out_time;
        }

        public string GetTradeID()
        {
            return record_id;
        }
    }
}