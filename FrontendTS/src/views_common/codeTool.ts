/**
 * 解析文件名，提取 project_code 和 workshop_code
 * 格式: "project-workshop-..."，以 "-" 分割，第一部分为 project_code，第二部分为 workshop_code
 * @param filename 文件名字符串
 * @returns [project_code, workshop_code] 元组，不存在则返回空字符串
 */
export function parseCodes(filename: string): [string, string] {
  if (!filename) return ['', ''];
  const [project = '', workshop = ''] = filename.split('-');
  return [project, workshop];
}
