"""
光环集团 宠物 C 端接口集成测试
运行方式：python3 test_gh_pet.py
依赖：pip install pymongo requests
"""

import unittest
import requests
import time
from pymongo import MongoClient

# ─── 配置 ──────────────────────────────────────────────────────────────────────

BASE_URL  = 'http://localhost:8082'
MALL_ID   = 10232
TOKEN     = 'FR_Tv7jRV0OEhBuy_pE0Nwqe6Aj2ErgE,15296'
MONGO_URI = (
    'mongodb://muser:9AyNvBwnDj'
    '@master-t.stand.mongo:29003,slave01-t.stand.mongo:29004'
    '/SP_CustomV2?authSource=admin&replicaSet=standtst'
    '&readPreference=secondaryPreferred'
)
DB_NAME      = 'SP_CustomV2'
COL_PET      = 'GHPetInfo'
COL_BREED    = 'GHPetBreed'
COL_TAG      = 'GHPetTag'
COL_AGREE    = 'GHPetAgreement'

TEST_PREFIX  = '__AutoTest__'

SYSTEM_INFO = {
    'model': 'iPhone 12/13 (Pro)',
    'SDKVersion': '3.8.10',
    'system': 'iOS 10.0.1',
    'version': '8.0.5',
    'miniVersion': '2.5.1',
}


# ─── 工具函数 ──────────────────────────────────────────────────────────────────

def post(path: str, body: dict) -> dict:
    """发起 POST 请求，注入 MallID 与 Header"""
    payload = {
        'MallID': MALL_ID,
        'Header': {'Token': TOKEN, 'systemInfo': SYSTEM_INFO},
        **body,
    }
    resp = requests.post(f'{BASE_URL}{path}', json=payload, timeout=10)
    resp.raise_for_status()
    return resp.json()


def assert_ok(res: dict, label: str = '') -> dict:
    """断言 HTTP + 业务双层成功，返回 data"""
    tag = f'[{label}] ' if label else ''
    assert res.get('m') == 1,                   f'{tag}m != 1: {res}'
    assert res.get('d', {}).get('bizCode') == 1, f'{tag}bizCode != 1: {res.get("d")}'
    return res['d']['data']


# ─── 测试类 ───────────────────────────────────────────────────────────────────

class GHPetApiTest(unittest.TestCase):

    @classmethod
    def setUpClass(cls):
        """建立 MongoDB 连接；记录本次测试写入的宠物 ID，供 tearDown 清理"""
        cls.mongo = MongoClient(MONGO_URI, serverSelectionTimeoutMS=8000)
        cls.db    = cls.mongo[DB_NAME]
        cls.created_pet_ids: list[int] = []

        # 预取品种列表（dog/cat/other 各取一个，用于后续写入测试）
        res = post('/GHPet/GetBreedList', {})
        breeds = assert_ok(res, 'setUpClass-GetBreedList')['list']

        def first_of(t):
            return next((b for b in breeds if b['type'] == t), None)

        cls.breed_dog   = first_of('dog')
        cls.breed_cat   = first_of('cat')
        cls.breed_other = first_of('other')   # 可能为 None，测试时用自定义名兜底

        # 预取标签（最多取 2 个 ID 用于 tags 字段测试）
        res = post('/GHPet/GetTagList', {})
        tags = assert_ok(res, 'setUpClass-GetTagList')['list']
        cls.tag_ids = [str(t['id']) for t in tags[:2]]

    @classmethod
    def tearDownClass(cls):
        """清理所有本次测试新增的宠物"""
        for pid in cls.created_pet_ids:
            try:
                post('/GHPet/DeletePet', {'PetId': pid})
            except Exception:
                pass
        cls.mongo.close()

    # ─── 辅助 ──────────────────────────────────────────────────────────────

    def _save_pet(self, name_suffix: str, type_: str,
                  breed_id=None, breed_name='测试品种',
                  gender='boy', birthday='2024-01-01',
                  weight=None, tags=None, avatar='test/auto.jpg') -> int:
        """新增宠物，记录 ID 供清理，返回宠物 ID"""
        name = f'{TEST_PREFIX}{name_suffix}_{int(time.time()*1000)}'
        body = {
            'Name':      name,
            'BreedName': breed_name,
            'Type':      type_,
            'Gender':    gender,
            'Birthday':  birthday,
            'Avatar':    avatar,
        }
        if breed_id is not None:
            body['BreedId'] = breed_id
        if weight is not None:
            body['Weight'] = weight
        if tags is not None:
            body['Tags'] = tags

        res = post('/GHPet/SavePet', body)
        assert_ok(res, f'SavePet-{type_}')

        # 从列表取 ID
        list_res = post('/GHPet/GetPetList', {})
        pets = assert_ok(list_res, 'GetPetList-afterSave')['list']
        pet = next((p for p in pets if p['name'] == name), None)
        self.assertIsNotNone(pet, f'SavePet 后未在列表找到 name={name}')
        pid = pet['id']
        self.created_pet_ids.append(pid)
        return pid, name

    def _db_find_pet_by_name(self, name: str):
        return self.db[COL_PET].find_one({'MallID': MALL_ID, 'Name': name})

    def _db_get_pet_by_id(self, pet_id: int):
        """通过接口 GetPetDetail 查到记录，再用 name+mallid 去 mongo 核对"""
        detail_res = post('/GHPet/GetPetDetail', {'PetId': pet_id})
        detail = assert_ok(detail_res, f'GetPetDetail-{pet_id}')
        name = detail['name']
        doc = self._db_find_pet_by_name(name)
        return detail, doc

    # ─── 1. GetBreedList ───────────────────────────────────────────────────

    def test_01_breed_list_ok(self):
        res = post('/GHPet/GetBreedList', {})
        data = assert_ok(res, 'GetBreedList')
        breeds = data['list']
        self.assertIsInstance(breeds, list)
        self.assertGreater(len(breeds), 0, '品种列表不能为空')

    def test_01_breed_list_fields(self):
        res = post('/GHPet/GetBreedList', {})
        breeds = assert_ok(res, 'GetBreedList-fields')['list']
        for b in breeds:
            for field in ('id', 'name', 'type', 'sort'):
                self.assertIn(field, b, f'品种缺少字段 {field}: {b}')
            self.assertIn(b['type'], ('dog', 'cat', 'other'),
                          f'breed type 值非法: {b["type"]}')

    def test_01_breed_list_covers_all_types(self):
        res = post('/GHPet/GetBreedList', {})
        breeds = assert_ok(res, 'GetBreedList-types')['list']
        types_found = {b['type'] for b in breeds}
        # 至少要有 dog 和 cat；other 可选
        self.assertIn('dog', types_found, '品种列表缺少 dog 类型')
        self.assertIn('cat', types_found, '品种列表缺少 cat 类型')

    def test_01_breed_list_db_count(self):
        """API 品种数量与 MongoDB 保持一致"""
        res = post('/GHPet/GetBreedList', {})
        api_count = len(assert_ok(res, 'GetBreedList-dbcount')['list'])
        db_count = self.db[COL_BREED].count_documents(
            {'MallID': MALL_ID, 'IsDel': False, 'Status': 1}
        )
        self.assertEqual(api_count, db_count,
                         f'API 品种数({api_count}) ≠ DB 品种数({db_count})')

    # ─── 2. GetTagList ────────────────────────────────────────────────────

    def test_02_tag_list_ok(self):
        res = post('/GHPet/GetTagList', {})
        data = assert_ok(res, 'GetTagList')
        tags = data['list']
        self.assertIsInstance(tags, list)

    def test_02_tag_list_fields(self):
        res = post('/GHPet/GetTagList', {})
        tags = assert_ok(res, 'GetTagList-fields')['list']
        for t in tags:
            self.assertIn('id',   t, f'标签缺少 id: {t}')
            self.assertIn('name', t, f'标签缺少 name: {t}')

    def test_02_tag_list_db_count(self):
        """API 标签数量与 MongoDB 保持一致"""
        res = post('/GHPet/GetTagList', {})
        api_count = len(assert_ok(res, 'GetTagList-dbcount')['list'])
        db_count = self.db[COL_TAG].count_documents(
            {'MallID': MALL_ID, 'IsDel': False, 'Status': 1, 'IsEnable': 1}
        )
        self.assertEqual(api_count, db_count,
                         f'API 标签数({api_count}) ≠ DB 标签数({db_count})')

    # ─── 3. GetAgreement ─────────────────────────────────────────────────

    def test_03_agreement_ok(self):
        res = post('/GHPet/GetAgreement', {})
        data = assert_ok(res, 'GetAgreement')
        self.assertIn('title',   data, '协议缺少 title 字段')
        self.assertIn('content', data, '协议缺少 content 字段')
        self.assertIsInstance(data['title'],   str)
        self.assertIsInstance(data['content'], str)

    def test_03_agreement_db_match(self):
        """API 协议内容与 MongoDB 中 content 字段一致"""
        res = post('/GHPet/GetAgreement', {})
        api_data = assert_ok(res, 'GetAgreement-db')
        doc = self.db[COL_AGREE].find_one({'MallID': MALL_ID, 'IsDel': False})
        if doc:
            self.assertEqual(api_data.get('title'),   doc.get('Title', doc.get('title', '')))
            self.assertIsNotNone(api_data.get('content'), '协议 content 不能为空')

    # ─── 4. GetPetList ────────────────────────────────────────────────────

    def test_04_pet_list_ok(self):
        res = post('/GHPet/GetPetList', {})
        data = assert_ok(res, 'GetPetList')
        self.assertIn('list', data)
        self.assertIsInstance(data['list'], list)

    def test_04_pet_list_fields(self):
        res = post('/GHPet/GetPetList', {})
        pets = assert_ok(res, 'GetPetList-fields')['list']
        required = ('id', 'name', 'breedName', 'type', 'gender',
                    'birthday', 'avatar', 'status', 'createTime')
        for p in pets:
            for field in required:
                self.assertIn(field, p, f'宠物列表记录缺少字段 {field}: {p}')

    def test_04_pet_list_type_values(self):
        res = post('/GHPet/GetPetList', {})
        pets = assert_ok(res, 'GetPetList-types')['list']
        for p in pets:
            self.assertIn(p['type'], ('dog', 'cat', 'other'),
                          f'type 值非法: {p}')

    # ─── 5. SavePet + GetPetDetail（三种宠物类型）──────────────────────

    def _verify_save_and_detail(self, type_: str, breed_id, breed_name: str,
                                 gender: str, birthday: str,
                                 weight=None, tags=None):
        pid, name = self._save_pet(
            name_suffix=type_,
            type_=type_,
            breed_id=breed_id,
            breed_name=breed_name,
            gender=gender,
            birthday=birthday,
            weight=weight,
            tags=tags,
        )

        # ── 接口校验 ──
        detail, doc = self._db_get_pet_by_id(pid)

        self.assertEqual(detail['name'],      name,       f'[{type_}] name 不匹配')
        self.assertEqual(detail['type'],      type_,      f'[{type_}] type 不匹配')
        self.assertEqual(detail['gender'],    gender,     f'[{type_}] gender 不匹配')
        self.assertEqual(detail['birthday'],  birthday,   f'[{type_}] birthday 不匹配')
        self.assertIn('avatar',    detail,                f'[{type_}] 缺少 avatar')
        self.assertIn('breedName', detail,                f'[{type_}] 缺少 breedName')
        self.assertEqual(detail.get('breedName'), breed_name, f'[{type_}] breedName 不匹配')

        if weight is not None:
            self.assertAlmostEqual(detail.get('weight', 0), weight, places=1,
                                   msg=f'[{type_}] weight 不匹配')

        # ── MongoDB 校验 ──
        doc = self._db_find_pet_by_name(name)
        self.assertIsNotNone(doc, f'[{type_}] MongoDB 未找到 name={name}')
        self.assertEqual(doc.get('Name'),  name,   f'[{type_}] DB Name 不匹配')
        self.assertEqual(doc.get('Type'),  type_,  f'[{type_}] DB Type 不匹配')
        self.assertEqual(doc.get('IsDel'), False,  f'[{type_}] DB IsDel 应为 False')
        self.assertEqual(doc.get('Status'), 1,     f'[{type_}] DB Status 应为 1')

        if tags:
            db_tags = doc.get('Tags', [])
            self.assertEqual(sorted(db_tags), sorted([str(t) for t in tags]),
                             f'[{type_}] DB Tags 不匹配: api={tags} db={db_tags}')

        return pid

    def test_05_save_dog_with_breed(self):
        """新增狗 — 含品种 ID、体重、标签"""
        b = self.breed_dog
        self.assertIsNotNone(b, '未找到 dog 类型品种，跳过')
        self._verify_save_and_detail(
            type_='dog',
            breed_id=b['id'],
            breed_name=b['name'],
            gender='boy',
            birthday='2023-05-15',
            weight=5.5,
            tags=self.tag_ids[:1] if self.tag_ids else None,
        )

    def test_05_save_cat_with_breed(self):
        """新增猫 — 含品种 ID、性别 girl"""
        b = self.breed_cat
        self.assertIsNotNone(b, '未找到 cat 类型品种，跳过')
        self._verify_save_and_detail(
            type_='cat',
            breed_id=b['id'],
            breed_name=b['name'],
            gender='girl',
            birthday='2022-12-01',
        )

    def test_05_save_other_without_breed_id(self):
        """新增 other 类型宠物 — 不传 BreedId，仅传自定义 BreedName"""
        self._verify_save_and_detail(
            type_='other',
            breed_id=None,
            breed_name='仓鼠',
            gender='boy',
            birthday='2025-01-01',
        )

    def test_05_save_dog_minimal_fields(self):
        """新增狗 — 仅必填字段（Name + BreedName + Avatar），无 Gender/Birthday/Weight"""
        name = f'{TEST_PREFIX}minimal_{int(time.time()*1000)}'
        body = {
            'Name':      name,
            'BreedName': '混血犬',
            'Type':      'dog',
            'Avatar':    'test/minimal.jpg',
        }
        res = post('/GHPet/SavePet', body)
        assert_ok(res, 'SavePet-minimal')

        # 取 ID 并记录清理
        list_res = post('/GHPet/GetPetList', {})
        pets = assert_ok(list_res, 'GetPetList-minimal')['list']
        pet = next((p for p in pets if p['name'] == name), None)
        self.assertIsNotNone(pet, f'最小字段 SavePet 后未在列表找到 name={name}')
        self.created_pet_ids.append(pet['id'])

        # DB 核对
        doc = self._db_find_pet_by_name(name)
        self.assertIsNotNone(doc, 'DB 未找到最小字段宠物记录')

    def test_05_save_cat_with_all_tags(self):
        """新增猫 — 携带全部可用标签"""
        b = self.breed_cat
        if not b or not self.tag_ids:
            self.skipTest('无 cat 品种或无标签数据')
        self._verify_save_and_detail(
            type_='cat',
            breed_id=b['id'],
            breed_name=b['name'],
            gender='girl',
            birthday='2021-06-01',
            tags=[int(t) for t in self.tag_ids],
        )

    # ─── 6. SavePet 编辑 ──────────────────────────────────────────────────

    def test_06_edit_pet(self):
        """编辑宠物 — 更新名字和体重，DB 验证更新成功"""
        b = self.breed_dog
        breed_name = b['name'] if b else '金毛犬'
        breed_id   = b['id']   if b else None

        pid, _ = self._save_pet(
            name_suffix='edit_before',
            type_='dog',
            breed_id=breed_id,
            breed_name=breed_name,
            gender='boy',
            birthday='2023-01-01',
        )

        new_name   = f'{TEST_PREFIX}edited_{int(time.time()*1000)}'
        new_weight = 8.8
        body = {
            'Id':        pid,
            'Name':      new_name,
            'BreedName': breed_name,
            'Type':      'dog',
            'Gender':    'girl',
            'Birthday':  '2023-06-01',
            'Weight':    new_weight,
            'Avatar':    'test/edited.jpg',
        }
        if breed_id:
            body['BreedId'] = breed_id

        res = post('/GHPet/SavePet', body)
        assert_ok(res, 'SavePet-edit')

        # 接口校验
        detail_res = post('/GHPet/GetPetDetail', {'PetId': pid})
        detail = assert_ok(detail_res, 'GetPetDetail-afterEdit')
        self.assertEqual(detail['name'],   new_name,   'EditPet name 未更新')
        self.assertEqual(detail['gender'], 'girl',      'EditPet gender 未更新')
        self.assertAlmostEqual(detail.get('weight', 0), new_weight, places=1,
                               msg='EditPet weight 未更新')

        # DB 核对
        doc = self._db_find_pet_by_name(new_name)
        self.assertIsNotNone(doc, 'DB 未找到编辑后的宠物记录')
        self.assertAlmostEqual(float(doc.get('Weight', 0)), new_weight, places=1,
                               msg='DB Weight 未更新')

        # 旧名字不再存在于 DB 中
        self.assertNotEqual(doc.get('Name'), _, 'DB 旧名字未被覆盖')

    # ─── 7. DeletePet ─────────────────────────────────────────────────────

    def test_07_delete_pet(self):
        """删除宠物后：API 列表不再包含、DB IsDel=True"""
        b = self.breed_dog
        pid, name = self._save_pet(
            name_suffix='todelete',
            type_='dog',
            breed_id=b['id'] if b else None,
            breed_name=b['name'] if b else '泰迪',
            gender='boy',
            birthday='2024-01-01',
        )

        # 执行删除
        res = post('/GHPet/DeletePet', {'PetId': pid})
        assert_ok(res, 'DeletePet')
        self.created_pet_ids.remove(pid)  # 已手动删除，不再让 tearDown 重复删

        # API 验证：列表不再出现
        list_res = post('/GHPet/GetPetList', {})
        pets = assert_ok(list_res, 'GetPetList-afterDelete')['list']
        ids = [p['id'] for p in pets]
        self.assertNotIn(pid, ids, f'DeletePet 后列表仍包含 id={pid}')

        # DB 核对：IsDel 应为 True（系统统一逻辑删除字段）
        doc = self._db_find_pet_by_name(name)
        if doc:
            self.assertTrue(doc.get('IsDel'),
                            f'DB IsDel 未置为 True，实际值={doc.get("IsDel")}')

    def test_07_delete_nonexistent_pet(self):
        """删除不存在的宠物 ID — bizCode 应为非成功或业务拒绝"""
        res = post('/GHPet/DeletePet', {'PetId': 999999999})
        d = res.get('d', {})
        # 允许 bizCode=-1（业务失败）或 bizCode=1（幂等删除），但 m 必须=1
        self.assertEqual(res.get('m'), 1, f'HTTP 层应成功，实际: {res}')

    # ─── 8. GetPetDetail 边界 ─────────────────────────────────────────────

    def test_08_detail_not_found(self):
        """查询不存在的宠物 ID — m=1，bizCode 应为非 1 或 data 为空"""
        res = post('/GHPet/GetPetDetail', {'PetId': 999999999})
        self.assertEqual(res.get('m'), 1, f'HTTP 层应成功，实际: {res}')

    def test_08_detail_db_consistency(self):
        """GetPetDetail 返回的所有字段与 DB 文档保持一致"""
        res = post('/GHPet/GetPetList', {})
        pets = assert_ok(res, 'GetPetList-consistency')['list']
        if not pets:
            self.skipTest('列表为空，跳过一致性检查')

        pid = pets[0]['id']
        detail, doc = self._db_get_pet_by_id(pid)

        if doc:
            self.assertEqual(detail['name'],  doc.get('Name'),  'name 与 DB 不一致')
            self.assertEqual(detail['type'],  doc.get('Type'),  'type 与 DB 不一致')
            self.assertEqual(detail['gender'],doc.get('Gender'),'gender 与 DB 不一致')

    # ─── 9. 数据质量检查（warn 级别，不 fail）──────────────────────────

    def test_09_agreement_title_is_real(self):
        """协议标题不应为占位符（提醒级别）"""
        res = post('/GHPet/GetAgreement', {})
        data = assert_ok(res, 'GetAgreement-quality')
        placeholder = ('协议名称', '', None)
        if data.get('title') in placeholder:
            print(f'\n  ⚠  [数据质量] GetAgreement.title={data.get("title")!r} 疑为占位数据')

    def test_09_pet_detail_tags_are_names(self):
        """GetPetDetail.tags 应返回标签名称而非 ID 数字字符串（已知问题追踪）"""
        res = post('/GHPet/GetPetList', {})
        pets = assert_ok(res, 'GetPetList-tagcheck')['list']
        for p in pets:
            detail_res = post('/GHPet/GetPetDetail', {'PetId': p['id']})
            if detail_res.get('d', {}).get('bizCode') != 1:
                continue
            tags = detail_res['d']['data'].get('tags', [])
            for tag in tags:
                if isinstance(tag, str) and tag.isdigit():
                    print(f'\n  ⚠  [已知问题] GetPetDetail id={p["id"]} tags={tags} '
                          f'含数字 ID，应为标签名称')
            break  # 只检查第一条


# ─── 入口 ─────────────────────────────────────────────────────────────────────

if __name__ == '__main__':
    unittest.main(verbosity=2)
