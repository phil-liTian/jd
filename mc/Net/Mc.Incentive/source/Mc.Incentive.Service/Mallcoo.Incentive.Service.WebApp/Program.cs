using Mallcoo.AspNetCore.Converters;
using Mallcoo.AspNetCore.Mvc;
using Mallcoo.Incentive.Service.WebApp.Core;
using Mc.Incentive.Service.HostCore.Core;
using Mc.Incentive.Service.Redis;
using MongoDB.Repository;
using Newtonsoft.Json;
using Newtonsoft.Json.Converters;
using Newtonsoft.Json.Serialization;

var builder = WebApplication.CreateBuilder(args);
// ����è���������
builder.ConfigureMallcooMvcHosting(options =>
{
    options.EnableMinThreads = true; // ������С��Ծ�߳��Լ���¼������־
    options.AllowSynchronousIO = true; // ���ݾɰ������ͬ����ȡRequest Body���⣬������
});
builder.Services.AddSystemWebAdapters();

// Add services to the container.

builder.Services.AddControllers()
    .ConfigureApiBehaviorOptions(options =>
    {
        // WARNING!!! ���ݾɰ棨��ʹ��Model����У�飩���磺���������ö��ֵ�����ڣ���᷵��400����
        options.SuppressModelStateInvalidFilter = true;
    })
    .AddNewtonsoftJson(options =>
    {
        // �޸�ʱ������л���ʽ
        options.SerializerSettings.Converters.Add(new MyCustomDateTimeConverter() { DateTimeFormat = "yyyy/MM/dd HH:mm:ss" });
        options.SerializerSettings.ContractResolver = new DefaultContractResolver();
        options.SerializerSettings.NullValueHandling = NullValueHandling.Ignore;
    });
// Learn more about configuring Swagger/OpenAPI at https://aka.ms/aspnetcore/swashbuckle
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

builder.Services.AddSingleton<LockAsync_Redis>();
builder.Services.AddRepositoryContainer();
//��ʼ����ؽӿڿͻ���
ServiceConfig.InitShardServiceClient();

var app = builder.Build();

// ʹ��è���������
app.UseMallcooMvcHandler(options =>
{
    options.EnableBuffering = true; // ֧�ֶ�ζ�ȡRequest Body����
});
// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
    app.UseHttpsRedirection();
}

app.UseAuthorization();
app.UseSystemWebAdapters();

app.MapControllers();

app.Run();
