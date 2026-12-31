/**
 * 报名列表表格渲染函数
 * 用于处理 SignListView 接口返回的 JSON 数据并生成 HTML 表格
 */

function renderSignListTable(response, groupID) {
    // 处理不同格式的响应数据
    if (typeof response === 'string') {
        // 如果是HTML字符串，直接返回
        return response;
    }
    
    // 如果返回的是JSON数据，生成HTML表格
    if (response && response.success && response.d && response.d.data) {
        return $('#divList').html(generateSignListTableHTML(response.d, groupID));
    }
    
    // 如果返回的是数组数据，生成HTML
    if (response && Array.isArray(response)) {
        return generateSignListTableHTML({ data: response, totalCount: response.length, page: 1, pageSize: response.length }, groupID);
    }
    
    return '<div class="tableinner"><table class="table"><tbody><tr><td>暂无数据</td></tr></tbody></table></div>';
}

function generateSignListTableHTML(data, groupID) {
    const { data: listData, totalCount, page, pageSize } = data;
    
    let html = [];
    
    // 表格头部
    html.push('<div class="tableinner table-responsive">');
    html.push('<table class="table table-striped table-bordered table-hover fixed_table" id="addmembertable">');
    html.push('<thead>');
    html.push('<tr>');
    
    // 复选框列（如果需要审核）
    html.push('<th><input type="checkbox" name="all" onclick="checkAll(this);" /></th>');
    
    html.push('<th>用户ID</th>');
    html.push('<th>会员卡号</th>');
    html.push('<th>会员卡等级</th>');
    html.push('<th>会员姓名</th>');
    html.push('<th>用户手机号</th>');
    html.push('<th>场次名称</th>');
    html.push('<th>报名信息</th>');
    html.push('<th class="sorting" onclick="List.toggleSort(this, \'SignTime\')"><span>报名时间<i class="sorticon"></i></span></th>');
    html.push('<th>场次时间</th>');
    html.push('<th>审核状态</th>');
    html.push('<th>审核人</th>');
    html.push('<th>是否签到</th>');
    html.push('<th>报名来源</th>');
    html.push('<th>操作</th>');
    html.push('</tr>');
    html.push('</thead>');
    
    // 表格主体
    html.push('<tbody>');
    
    if (listData && listData.length > 0) {
        listData.forEach((item, index) => {
            let vedioStr = '';
            let tips = '';
            let dictionaries = [];
            let isShow = false;
            
            html.push('<tr>');
            
            // 复选框
            if (item.AuditStatus === 1) { // 待审核
                html.push(`<td><input type="checkbox" name="item" value="${item.ID}" onclick="initCheckBoxAction(this);" /></td>`);
            } else {
                html.push('<td></td>');
            }
            
            html.push(`<td>${item.UID}</td>`);
            html.push(`<td><a href="/a/hui/Member/MallMemberEdit?mallID=${item.MallID || ''}&userid=${item.UID}&groupID=${groupID}" target="_blank">${item.CardNo}</a></td>`);
            html.push(`<td>${item.CardTypeId > 0 ? item.CardTypeName : ''}</td>`);
            html.push(`<td>${item.UserName}</td>`);
            html.push(`<td>${item.Mobile}</td>`);
            html.push(`<td>${item.SessionName}</td>`);
            
            // 报名信息
            if (item.PSingleFieldValueList && item.PSingleFieldValueList.length > 0) {
                let signInfo = '';
                item.PSingleFieldValueList.forEach(field => {
                    if (field.Value) {
                        signInfo += field.Desc + '：' + field.Value + '<br/>';
                    }
                });
                html.push(`<td>${signInfo}</td>`);
            } else {
                html.push('<td></td>');
            }
            
            html.push(`<td>${formatDateTime(item.SignTime)}</td>`);
            
            // 场次时间
            let actSessionTime = '';
            if (item.Version === 2) {
                actSessionTime = `${formatDate(item.SessionStartTime)} ${formatTime(item.SessionStartTime)}~${formatTime(item.SessionEndTime)}`;
            }
            html.push(`<td>${actSessionTime}</td>`);
            
            // 审核状态
            html.push(`<td>${getAuditStatusText(item.AuditStatus)}</td>`);
            html.push(`<td>${item.AuditOperatorID === 0 ? '' : item.AuditOperator}</td>`);
            
            // 是否签到
            if (item.AuditStatus === 1 || item.AuditStatus === 3) {
                html.push('<td></td>');
            } else {
                html.push(`<td>${item.IsConsumed ? '是' : '否'}</td>`);
            }
            
            // 报名来源
            html.push(`<td>${item.SignSource === 2 ? '线下报名' : '线上报名'}</td>`);
            
            // 操作按钮
            html.push('<td>');
            if (item.AuditStatus === 1) { // 待审核
                isShow = true;
                html.push(`<a href="javascript:void(0)" class="btn default btn-xs purple" onclick="changeEnabledStatus(${item.ID});"><i class="icon-edit"></i>通过</a>`);
                html.push(`<a href="javascript:void(0)" class="btn default btn-xs purple" onclick="changeDisabledStatus(${item.ID});"><i class="icon-edit"></i>驳回</a>`);
            }
            
            // 预览详情按钮
            if (item.PSingleFieldValueList && item.PSingleFieldValueList.length > 0) {
                const photosInfo = getPhotoInfo(item.PSingleFieldValueList);
                const tipsInfo = getTipsInfo(item.PSingleFieldValueList);
                
                // 对 JSON 字符串进行转义，避免引号冲突
                const tipsInfoJson = JSON.stringify(tipsInfo).replace(/"/g, '\'');
                console.log('tipsInfoJson', tipsInfoJson);
                
                
                html.push(`<a href="javascript:void(0)" class="btn default btn-xs purple" onclick="List.showSignModel('${photosInfo}','${vedioStr}',${tipsInfoJson},${item.ID},${isShow ? 1 : 0});"><i class="icon-edit"></i>预览详情</a>`);
            }
            
            html.push('</td>');
            html.push('</tr>');
        });
    } else {
        html.push('<tr><td colspan="14" style="text-align: center;">暂无数据</td></tr>');
    }
    
    html.push('</tbody>');
    html.push('</table>');
    html.push('</div>');
    
    // 分页控件
    html.push(generatePaginationHTML(totalCount, page, pageSize));
    
    return html.join('');
}

function generatePaginationHTML(totalCount, currentPage, pageSize) {
    const totalPages = Math.ceil(totalCount / pageSize);
    // if (totalPages <= 1) {
    //     return '';
    // }
    
    let html = [];
    html.push('<nav class="pagination-container">');
    html.push('<div class="dataTables_info">');
    html.push(`共${totalCount}条数据，共${totalPages}页`);
    html.push('</div>');
    html.push('<div class="dataTables_paginate">');
    html.push('<ul class="pagination">');
    
    // 首页
    html.push(`<li class="${currentPage <= 1 ? 'disabled' : ''}">`);
    if (currentPage > 1) {
        html.push(`<a href="javascript:void(0)" onclick="List.getList(1)">首页</a>`);
    } else {
        html.push('<a href="javascript:void(0)">首页</a>');
    }
    html.push('</li>');
    
    // 上一页
    html.push(`<li class="${currentPage <= 1 ? 'disabled' : ''}">`);
    if (currentPage > 1) {
        html.push(`<a href="javascript:void(0)" onclick="List.getList(${currentPage - 1})">«</a>`);
    } else {
        html.push('<a href="javascript:void(0)">«</a>');
    }
    html.push('</li>');
    
    // 页码
    const startPage = Math.max(1, currentPage - 2);
    const endPage = Math.min(totalPages, currentPage + 2);
    
    for (let i = startPage; i <= endPage; i++) {
        if (i === currentPage) {
            html.push(`<li class="active"><a href="javascript:void(0)">${i}</a></li>`);
        } else {
            html.push(`<li><a href="javascript:void(0)" onclick="List.getList(${i})">${i}</a></li>`);
        }
    }
    
    // 下一页
    html.push(`<li class="${currentPage >= totalPages ? 'disabled' : ''}">`);
    if (currentPage < totalPages) {
        html.push(`<a href="javascript:void(0)" onclick="List.getList(${currentPage + 1})">»</a>`);
    } else {
        html.push('<a href="javascript:void(0)">»</a>');
    }
    html.push('</li>');
    
    // 尾页
    html.push(`<li class="${currentPage >= totalPages ? 'disabled' : ''}">`);
    if (currentPage < totalPages) {
        html.push(`<a href="javascript:void(0)" onclick="List.getList(${totalPages})">尾页</a>`);
    } else {
        html.push('<a href="javascript:void(0)">尾页</a>');
    }
    html.push('</li>');
    
    html.push('</ul>');
    html.push('</div>');
    html.push('</nav>');
    
    return html.join('');
}

function formatDateTime(date) {
    if (!date) return '';
    const d = new Date(date);
    return d.getFullYear() + '-' + 
           String(d.getMonth() + 1).padStart(2, '0') + '-' + 
           String(d.getDate()).padStart(2, '0') + ' ' + 
           String(d.getHours()).padStart(2, '0') + ':' + 
           String(d.getMinutes()).padStart(2, '0') + ':' + 
           String(d.getSeconds()).padStart(2, '0');
}

function formatDate(date) {
    if (!date) return '';
    const d = new Date(date);
    return d.getFullYear() + '-' + 
           String(d.getMonth() + 1).padStart(2, '0') + '-' + 
           String(d.getDate()).padStart(2, '0');
}

function formatTime(date) {
    if (!date) return '';
    const d = new Date(date);
    return String(d.getHours()).padStart(2, '0') + ':' + 
           String(d.getMinutes()).padStart(2, '0');
}

function getAuditStatusText(status) {
    const statusMap = {
        1: '待审核',
        2: '已通过',
        3: '未通过',
        5: '已取消'
    };
    return statusMap[status] || '';
}

function getPhotoInfo(fieldValueList) {
    if (!fieldValueList || !Array.isArray(fieldValueList)) {
        return '';
    }
    
    const photoInfo = {};
    fieldValueList.forEach((item, index) => {
        if (item.Value && (item.Value.endsWith('.jpg') || item.Value.endsWith('.png') || item.Value.endsWith('.gif'))) {
            photoInfo[item.Desc] = item.Value;
        }
    });
    
    return JSON.stringify(photoInfo);
}

function getTipsInfo(fieldValueList) {
    if (!fieldValueList || !Array.isArray(fieldValueList)) {
        return [];
    }
    
    const tips = [];
    fieldValueList.forEach(item => {
        if (item.Value && !(item.Value.endsWith('.jpg') || item.Value.endsWith('.png') || item.Value.endsWith('.gif') || item.Value.endsWith('.mp4'))) {
            tips.push({
                id: item.Desc,
                name: item.Value
            });
        }
    });
    
    return tips;
}

// 将函数挂载到全局window对象上
if (typeof window !== 'undefined') {
    window.renderSignListTable = renderSignListTable;
}