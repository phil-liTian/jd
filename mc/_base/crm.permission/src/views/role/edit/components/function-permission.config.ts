/*
 * @Author: phil
 * @Date: 2025-12-11 15:24:08
 */
export const treeData = [
  {
    id: 1,
    label: '运营平台',
    children: [
      {
        id: 2,
        label: '营销',
        children: [
          {
            id: 3,
            label: '券',
            children: [
              {
                id: 4,
                label: '券模版管理',
                children: [
                  {
                    id: 5,
                    label: '商场券',
                    children: [
                      {
                        id: 6,
                        label: '商场券页面',
                        permissions: [{ key: 'view', label: '查看' }], // 该节点的操作权限
                      },
                      {
                        id: 7,
                        label: '商场券模版列表',
                        checkList: [{ key: 'view', label: '查看' }],
                        permissions: [
                          { key: 'view', label: '查看' },
                          { key: 'create', label: '新增' },
                          { key: 'delete', label: '删除' },
                          { key: 'edit', label: '编辑' },
                          { key: 'search', label: '查询' },
                          { key: 'copy', label: '复制' },
                          { key: 'export_code', label: '券码导出' },
                        ],
                      },
                    ],
                  },
                ],
              },
            ],
          },
        ],
      },
    ],
  },
  {
    id: 1,
    label: '运营平台',
    children: [
      {
        id: 2,
        label: '营销',
        children: [
          {
            id: 3,
            label: '券',
            children: [
              {
                id: 4,
                label: '券模版管理',
                children: [
                  {
                    id: 5,
                    label: '商场券',
                    children: [
                      {
                        id: 6,
                        label: '商场券页面',
                        permissions: [{ key: 'view', label: '查看' }], // 该节点的操作权限
                      },
                      {
                        id: 7,
                        label: '商场券模版列表',
                        checkList: [{ key: 'view', label: '查看' }],
                        permissions: [
                          { key: 'view', label: '查看' },
                          { key: 'create', label: '新增' },
                          { key: 'delete', label: '删除' },
                          { key: 'edit', label: '编辑' },
                          { key: 'search', label: '查询' },
                          { key: 'copy', label: '复制' },
                          { key: 'export_code', label: '券码导出' },
                        ],
                      },
                    ],
                  },
                ],
              },
            ],
          },
        ],
      },
      {
        id: 2,
        label: '营销',
        children: [
          {
            id: 3,
            label: '券',
            children: [
              {
                id: 4,
                label: '券模版管理',
                children: [
                  {
                    id: 5,
                    label: '商场券',
                    children: [
                      {
                        id: 6,
                        label: '商场券页面',
                        permissions: [{ key: 'view', label: '查看' }], // 该节点的操作权限
                      },
                      {
                        id: 7,
                        label: '商场券模版列表',
                        checkList: [{ key: 'view', label: '查看' }],
                        permissions: [
                          { key: 'view', label: '查看' },
                          { key: 'create', label: '新增' },
                          { key: 'delete', label: '删除' },
                          { key: 'edit', label: '编辑' },
                          { key: 'search', label: '查询' },
                          { key: 'copy', label: '复制' },
                          { key: 'export_code', label: '券码导出' },
                        ],
                      },
                    ],
                  },
                ],
              },
            ],
          },
        ],
      },
    ],
  },
];
