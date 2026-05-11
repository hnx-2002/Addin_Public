import request from '@utility/request.ts';

const NAMESPACE = import.meta.env.VITE_NAMESPACE;

/**
 * 添加任务并解析
 * @param {Object} inData [实体]
 */
export function RetrievalTask(inData: object) {
  return request({
    method: 'post',
    url: '/' + NAMESPACE + '/HistRef/RetrievalTask',
    data: JSON.stringify(inData),
    timeout: -1,
  });
}
