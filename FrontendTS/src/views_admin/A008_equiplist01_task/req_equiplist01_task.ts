import request from '@utility/request.ts';

const NAMESPACE = import.meta.env.VITE_NAMESPACE;

/**
 * 添加任务并解析
 * @param {Object} inData [实体]
 */
export function AddAndParseTask(inData: object) {
  return request({
    method: 'post',
    url: '/' + NAMESPACE + '/Equiplist01_task/AddTask',
    data: JSON.stringify(inData),
    timeout: -1,
  });
}

/**
 * 根据主键集合删除，包括任务，设备，参数
 * @param {String} id [id字符串]
 */
export function DeleteTask(id: string) {
  return request({
    method: 'delete',
    url: '/' + NAMESPACE + '/Equiplist01_task/DeleteTask/' + id,
  });
}
