import urllib.request
import json

url = 'https://tracing.mallcoo.cn/Home/GetTraceLogs?PageIndex=1&PageSize=20&TraceId=&SystemId_host=m.mallcoo.cn%2Fapi%2Fuser&InvokeId=User%2FGetMallCardUpConditionV2&IsInvokeIdEqual=false&Code=&SysCode=&TimerMin=&TimerMax=&IsErr=false&Env=&Key=&KeyOperator=0&StartDate=2026-05-18+17%3A30%3A00&EndDate=2026-05-18+17%3A31%3A00&IsNotEqual=false&Syscode_isNotEqual=false&OrdertraceId=&SearchReq=10764&SearchReqOperator=0&MachineAddr=&ResponseSizeMin=&ResponseSizeMax='

req = urllib.request.Request(url)
req.add_header('Accept', '*/*')
req.add_header('Cookie', 'auth_user=EUMBWU; experimentation_subject_id=IjRmOWVhODA0LTNjNTEtNGJiYi04ZTdmLWIzZGQ4ZDI5ZjEyYiI%3D--4c612958420ee22847fee9608301795330383b10')
req.add_header('X-Requested-With', 'XMLHttpRequest')
req.add_header('User-Agent', 'Mozilla/5.0')
req.add_header('Referer', 'https://tracing.mallcoo.cn/')

with urllib.request.urlopen(req) as resp:
    data = json.loads(resp.read().decode())

items = data.get('TracingLogBoxList', [])
print("本页 Trace 条数: %d" % len(items))
print("=" * 80)

for i, box in enumerate(items):
    trace_id = box.get('TraceId', '')
    start_time = box.get('StartTime', '')
    end_time = box.get('EndTime', '')
    total_time = box.get('TotalTimeLength', '')
    is_exception = box.get('IsException', False)
    logs = box.get('TracingLogList', [])

    print("[%d] TraceId: %s" % (i+1, trace_id))
    print("     开始: %s  结束: %s  总耗时: %.1fms  异常: %s" % (
        start_time, end_time, total_time or 0, is_exception
    ))
    print("     子节点数: %d" % len(logs))

    # 找入口节点：m.mallcoo.cn/api/user 的 GetMallCardUpConditionV2
    main_log = None
    for log in logs:
        invoke_id = log.get('InvokeID', '').lower()
        system_id = log.get('SystemID', '').lower()
        context_type = log.get('ContextType', '')
        if 'getmallcardupcondition' in invoke_id and context_type == 'Server':
            main_log = log
            break

    # fallback: 找 RpcId = "0" 的 Server 节点
    if not main_log:
        for log in logs:
            if log.get('RpcId', '') == '0' and log.get('ContextType') == 'Server':
                main_log = log
                break

    if main_log:
        ext = main_log.get('Extensions', {})
        result_str = ext.get('Result', '') or ext.get('ResponseModel', '')
        req_str = ext.get('Params', '') or ext.get('RequestModel', '')
        print("     入口接口: %s  耗时: %.1fms  成功: %s" % (
            main_log.get('InvokeID',''), main_log.get('TimeLength', 0), main_log.get('IsSuccess','')
        ))
        if req_str:
            try:
                rq = json.loads(req_str)
                print("     Req: %s" % json.dumps(rq, ensure_ascii=False)[:400])
            except Exception:
                print("     Req: %s" % str(req_str)[:400])
        if result_str:
            try:
                r = json.loads(result_str)
                print("     Result: %s" % json.dumps(r, ensure_ascii=False))
            except Exception:
                print("     Result: %s" % result_str[:600])
    else:
        print("     (未找到入口节点，列出所有节点:)")
        for log in logs:
            print("       RpcId=%s InvokeID=%s ContextType=%s" % (
                log.get('RpcId',''), log.get('InvokeID',''), log.get('ContextType','')
            ))
    print("")