namespace Mc.OpenPlatform.ClientApp.ContractModel.DTO.API.V1.BI.Param
{
	/// <summary>
	/// 
	/// </summary>
	public class LocalEventDataImportParam : BaseParam
	{
		/// <summary>
		/// 事件类型
		/// </summary>
		public int EventType { get; set; }

		/// <summary>
		/// 事件数据（Json结构数据）
		/// </summary>
		public string EventData { get; set; }

		/// <summary>
		/// 商场ID
		/// </summary>
		public long MallID { get; set; }
	}
}