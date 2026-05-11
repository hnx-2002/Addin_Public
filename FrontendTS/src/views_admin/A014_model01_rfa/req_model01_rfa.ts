import request from '@utility/request.ts';

const NAMESPACE = import.meta.env.VITE_NAMESPACE;

/**
 * 添加任务并解析
 * @param {Object} inData [实体]
 */
export function AddModelByZip(inData: object) {
  return request({
    method: 'post',
    url: '/' + NAMESPACE + '/Model01_rfa/AddModelByZip',
    data: JSON.stringify(inData),
    timeout: -1,
  });
}
