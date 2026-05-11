using System;
using System.Collections.Generic;

namespace TPModel_gltf
{
    /// <summary>
    /// 场景
    /// </summary>
    public class TPScene
    {
        /// <summary>
        /// 默认使用当前导出的文件名作为场景名
        /// </summary>
        public string Name { get; set; }

        /// <summary>
        /// 节点的Id集合
        /// </summary>
        public List<Guid> NodeIds { get; set; }

        /// <summary>
        /// 构造函数
        /// </summary>
        /// <param name="name"></param>
        /// <returns></returns>
        public static TPScene InitScene(string name)
        {
            var scene = new TPScene();
            scene.Name = name;
            scene.NodeIds = new List<Guid>();
            return scene;
        }
    }


}

