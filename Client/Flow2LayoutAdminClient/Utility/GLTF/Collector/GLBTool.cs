using Autodesk.Revit.DB;
using System.Reflection;

namespace TPModel_gltf
{
    internal static class GLBTool
    {
        /// <summary>
        /// 检测图元的Category
        /// </summary>
        /// <param name="doc"></param>
        /// <param name="elemId"></param>
        /// <returns></returns>
        public static bool CheckElementCategory(Document doc, ElementId elemId)
        {
            Element elem = doc.GetElement(elemId);

            if (elem == null)
            {
                return false;
            }
            else
            {
                if (null == elem.Category)
                {
                    //判断一下如果是族，那么就返回true
                    if (doc.IsFamilyDocument)
                    {
                        return true;
                    }
                    else
                    {
                        ////FunCommon.WriteDebug(DebugList, "\r\n*** Non-category element!\r\n");
                        return false;
                    }
                }
                else
                {
                    if ((BuiltInCategory)elem.Category.Id.IntegerValue == BuiltInCategory.OST_Cameras ||
                        elem.Category.CategoryType == CategoryType.AnalyticalModel)
                    {
                        return false;
                    }
                    else
                    {
                        return true;
                    }
                }
            }
        }

        /// <summary>
        /// 利用反射来判断对象是否包含某个属性
        /// </summary>
        /// <param name="instance">object</param>
        /// <param name="propertyName">需要判断的属性</param>
        /// <returns>是否包含</returns>
        public static bool ContainProperty(this object instance, string propertyName)
        {
            if (instance != null && !string.IsNullOrEmpty(propertyName))
            {
                PropertyInfo _findedPropertyInfo = instance.GetType().GetProperty(propertyName);
                return (_findedPropertyInfo != null);
            }
            return false;
        }

        /// <summary>
        /// Revit Material转为 TPMaterial
        /// </summary>
        /// <param name="id"></param>
        /// <param name="material"></param>
        /// <returns></returns>
        public static TPMaterial MaterialCast(Material material)
        {
            return TPMaterial.CreateMaterial(
                material.UniqueId,
                material.Transparency,
                material.Color.Red / 256f,
                material.Color.Green / 256f,
                material.Color.Blue / 256f,
                1 - material.Transparency / 128f);
        }

        /// <summary>
        /// Revit Material转为 TPMaterial
        /// 指定透明度
        /// </summary>
        /// <param name="id"></param>
        /// <param name="material"></param>
        /// <returns></returns>
        public static TPMaterial MaterialCast(Material material, float a)
        {
            return TPMaterial.CreateMaterial(
                material.UniqueId,
                material.Transparency,
                material.Color.Red / 256f,
                material.Color.Green / 256f,
                material.Color.Blue / 256f,
                a);
        }
    }

}

