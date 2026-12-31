import request from '@/service';

export function listStorage(query: any) {
  return request({
    url: '/storage/list',
    method: 'get',
    params: query,
  });
}

export function createStorage(data: any) {
  return request({
    url: '/storage/create',
    method: 'post',
    headers: {
      'Content-Type': 'multipart/form-data',
    },
    data,
  });
}

export function createFileStorage(data: any) {
  return request({
    url: '/storage/createFile',
    method: 'post',
    headers: {
      'Content-Type': 'multipart/form-data',
    },
    data,
  });
}

export function readStorage(data: any) {
  return request({
    url: '/storage/read',
    method: 'get',
    data,
  });
}

export function updateStorage(data: any) {
  return request({
    url: '/storage/update',
    method: 'post',
    data,
  });
}

export function deleteStorage(data: any) {
  return request({
    url: '/storage/delete',
    method: 'post',
    data,
  });
}

// const uploadPath = process.env.BASE_API + '/storage/create'
const uploadPath = '/admin/storage/create';
export { uploadPath };
