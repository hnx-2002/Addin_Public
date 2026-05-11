# Revit Agent 全面功能设计

## 一、眼睛功能（Scan Methods）

### 1. 元素查询

| 方法名 | 描述 | 参数 | 返回值 |
|-------|------|------|-------|
| `get_all_elements()` | 获取模型中所有元素 | 无 | 元素ID列表 |
| `get_elements_by_category(category_name)` | 按类别获取元素 | category_name: str 类别名称 | 元素ID列表 |
| `get_elements_by_type(type_id)` | 按类型获取元素 | type_id: str 类型ID | 元素ID列表 |
| `get_elements_by_family(family_name)` | 按族获取元素 | family_name: str 族名称 | 元素ID列表 |
| `get_elements_by_view(view_id)` | 获取视图中的所有元素 | view_id: str 视图ID | 元素ID列表 |
| `get_elements_by_selection()` | 获取当前选中的元素 | 无 | 元素ID列表 |
| `get_elements_by_filter(filter_criteria)` | 按复杂条件过滤元素 | filter_criteria: dict 过滤条件 | 元素ID列表 |
| `get_elements_in_bounds(bounds)` | 获取边界内的元素 | bounds: Bounds 边界框 | 元素ID列表 |
| `get_element_by_id(element_id)` | 通过ID获取特定元素 | element_id: str 元素ID | 元素对象 |
| `get_elements_by_level(level_id)` | 获取特定标高的元素 | level_id: str 标高ID | 元素ID列表 |
| `get_elements_by_phase(phase_id)` | 获取特定阶段的元素 | phase_id: str 阶段ID | 元素ID列表 |
| `get_elements_by_workset(workset_id)` | 获取特定工作集的元素 | workset_id: str 工作集ID | 元素ID列表 |
| `get_elements_by_group(group_id)` | 获取组中的元素 | group_id: str 组ID | 元素ID列表 |
| `get_elements_by_room(room_id)` | 获取房间内的元素 | room_id: str 房间ID | 元素ID列表 |
| `get_elements_by_space(space_id)` | 获取空间内的元素 | space_id: str 空间ID | 元素ID列表 |
| `get_elements_by_workplane(workplane_id)` | 获取工作平面上的元素 | workplane_id: str 工作平面ID | 元素ID列表 |
| `get_elements_by_area(area_id)` | 获取面积内的元素 | area_id: str 面积ID | 元素ID列表 |

### 2. 参数查询

| 方法名 | 描述 | 参数 | 返回值 |
|-------|------|------|-------|
| `get_element_parameters(element_id)` | 获取元素的所有参数 | element_id: str 元素ID | 参数字典 |
| `get_parameter_value(element_id, parameter_name)` | 获取特定参数值 | element_id: str 元素ID<br>parameter_name: str 参数名称 | 参数值 |
| `get_parameter_value_by_guid(element_id, parameter_guid)` | 通过GUID获取参数值 | element_id: str 元素ID<br>parameter_guid: str 参数GUID | 参数值 |
| `get_elements_by_parameter(parameter_name, value, operator)` | 按参数值过滤元素 | parameter_name: str 参数名称<br>value: Any 参数值<br>operator: str 操作符(==, !=, >, <, >=, <=) | 元素ID列表 |
| `get_shared_parameters()` | 获取所有共享参数 | 无 | 共享参数列表 |
| `get_project_parameters()` | 获取所有项目参数 | 无 | 项目参数列表 |
| `get_element_parameter_byname(element_id, parameter_name)` | 通过名称获取元素参数 | element_id: str 元素ID<br>parameter_name: str 参数名称 | 参数对象 |
| `get_parameter_definition(parameter_id)` | 获取参数定义 | parameter_id: str 参数ID | 参数定义对象 |
| `get_parameter_units(parameter_id)` | 获取参数单位 | parameter_id: str 参数ID | 单位对象 |

### 3. 视图查询

| 方法名 | 描述 | 参数 | 返回值 |
|-------|------|------|-------|
| `get_all_views()` | 获取所有视图 | 无 | 视图ID列表 |
| `get_views_by_type(view_type)` | 按类型获取视图 | view_type: str 视图类型 | 视图ID列表 |
| `get_current_view()` | 获取当前活动视图 | 无 | 视图ID |
| `get_view_elements(view_id)` | 获取视图中的所有元素 | view_id: str 视图ID | 元素ID列表 |
| `get_view_properties(view_id)` | 获取视图属性 | view_id: str 视图ID | 属性字典 |
| `get_view_crop_box(view_id)` | 获取视图裁剪框 | view_id: str 视图ID | 裁剪框对象 |
| `get_view_filters(view_id)` | 获取视图过滤器 | view_id: str 视图ID | 过滤器ID列表 |
| `get_view_templates()` | 获取所有视图样板 | 无 | 视图样板ID列表 |
| `get_view_range(view_id)` | 获取视图范围 | view_id: str 视图ID | 视图范围对象 |
| `get_view_scale(view_id)` | 获取视图比例 | view_id: str 视图ID | 比例值 |
| `get_view_visibility_settings(view_id)` | 获取视图可见性设置 | view_id: str 视图ID | 可见性设置对象 |
| `get_view_detailing_level(view_id)` | 获取视图详细程度 | view_id: str 视图ID | 详细程度枚举 |
| `get_view_discipline(view_id)` | 获取视图专业 | view_id: str 视图ID | 专业枚举 |
| `get_view_phase(view_id)` | 获取视图阶段 | view_id: str 视图ID | 阶段ID |
| `get_view_browser_organization()` | 获取视图浏览器组织 | 无 | 视图浏览器组织对象 |

### 4. 模型信息

| 方法名 | 描述 | 参数 | 返回值 |
|-------|------|------|-------|
| `get_model_info()` | 获取模型基本信息 | 无 | 模型信息字典 |
| `get_model_categories()` | 获取模型中所有类别 | 无 | 类别ID列表 |
| `get_model_types(category_name)` | 获取特定类别的所有类型 | category_name: str 类别名称 | 类型ID列表 |
| `get_model_families()` | 获取模型中所有族 | 无 | 族ID列表 |
| `get_model_statistics()` | 获取模型统计信息 | 无 | 统计信息字典 |
| `get_model_phases()` | 获取模型中所有阶段 | 无 | 阶段ID列表 |
| `get_model_levels()` | 获取模型中所有标高 | 无 | 标高ID列表 |
| `get_model_grids()` | 获取模型中所有轴网 | 无 | 轴网ID列表 |
| `get_model_project_info()` | 获取项目信息 | 无 | 项目信息字典 |
| `get_model_units()` | 获取模型单位设置 | 无 | 单位设置对象 |
| `get_model_location()` | 获取模型位置信息 | 无 | 位置信息对象 |
| `get_model_site()` | 获取模型场地信息 | 无 | 场地信息对象 |
| `get_model_worksharing_status()` | 获取工作共享状态 | 无 | 工作共享状态对象 |
| `get_model_analytical_model_settings()` | 获取分析模型设置 | 无 | 分析模型设置对象 |

### 5. 几何信息

| 方法名 | 描述 | 参数 | 返回值 |
|-------|------|------|-------|
| `get_element_geometry(element_id)` | 获取元素几何信息 | element_id: str 元素ID | 几何对象 |
| `get_element_bounds(element_id)` | 获取元素边界框 | element_id: str 元素ID | 边界框对象 |
| `get_element_location(element_id)` | 获取元素位置 | element_id: str 元素ID | 位置对象 |
| `get_element_rotation(element_id)` | 获取元素旋转角度 | element_id: str 元素ID | 旋转角度 |
| `get_element_transform(element_id)` | 获取元素变换矩阵 | element_id: str 元素ID | 变换矩阵 |
| `get_element_visibility(element_id, view_id)` | 获取元素在视图中的可见性 | element_id: str 元素ID<br>view_id: str 视图ID | 布尔值 |
| `get_element_material_ids(element_id)` | 获取元素使用的材质ID | element_id: str 元素ID | 材质ID列表 |
| `get_element_solids(element_id)` | 获取元素的实体 | element_id: str 元素ID | 实体列表 |
| `get_element_faces(element_id)` | 获取元素的面 | element_id: str 元素ID | 面列表 |
| `get_element_edges(element_id)` | 获取元素的边 | element_id: str 元素ID | 边列表 |
| `get_element_vertices(element_id)` | 获取元素的顶点 | element_id: str 元素ID | 顶点列表 |
| `get_element_center_point(element_id)` | 获取元素中心点 | element_id: str 元素ID | 中心点坐标 |
| `get_element_volume(element_id)` | 获取元素体积 | element_id: str 元素ID | 体积值 |
| `get_element_area(element_id)` | 获取元素面积 | element_id: str 元素ID | 面积值 |
| `get_element_length(element_id)` | 获取元素长度 | element_id: str 元素ID | 长度值 |
| `get_element_perimeter(element_id)` | 获取元素周长 | element_id: str 元素ID | 周长值 |
| `get_element_intersections(element_id1, element_id2)` | 获取两元素的交点 | element_id1: str 元素1 ID<br>element_id2: str 元素2 ID | 交点列表 |

### 6. 关系查询

| 方法名 | 描述 | 参数 | 返回值 |
|-------|------|------|-------|
| `get_element_host(element_id)` | 获取元素的宿主 | element_id: str 元素ID | 宿主元素ID |
| `get_element_hosted_elements(host_id)` | 获取宿主上的所有元素 | host_id: str 宿主元素ID | 元素ID列表 |
| `get_element_instances(type_id)` | 获取类型的所有实例 | type_id: str 类型ID | 实例ID列表 |
| `get_element_dependencies(element_id)` | 获取元素依赖关系 | element_id: str 元素ID | 依赖元素ID列表 |
| `get_element_references(element_id)` | 获取元素的引用 | element_id: str 元素ID | 引用列表 |
| `get_element_connections(element_id)` | 获取元素的连接关系 | element_id: str 元素ID | 连接元素ID列表 |
| `get_element_groups(element_id)` | 获取元素所属的组 | element_id: str 元素ID | 组ID列表 |
| `get_group_members(group_id)` | 获取组中的成员 | group_id: str 组ID | 元素ID列表 |
| `get_element_room(element_id)` | 获取元素所在的房间 | element_id: str 元素ID | 房间ID |
| `get_element_space(element_id)` | 获取元素所在的空间 | element_id: str 元素ID | 空间ID |
| `get_element_area(element_id)` | 获取元素所在的面积 | element_id: str 元素ID | 面积ID |
| `get_element_phases(element_id)` | 获取元素的阶段信息 | element_id: str 元素ID | 阶段信息字典 |
| `get_element_design_option(element_id)` | 获取元素的设计选项 | element_id: str 元素ID | 设计选项ID |

### 7. 明细表查询

| 方法名 | 描述 | 参数 | 返回值 |
|-------|------|------|-------|
| `get_all_schedules()` | 获取所有明细表 | 无 | 明细表ID列表 |
| `get_schedule_items(schedule_id)` | 获取明细表中的所有项 | schedule_id: str 明细表ID | 项列表 |
| `get_schedule_fields(schedule_id)` | 获取明细表字段 | schedule_id: str 明细表ID | 字段列表 |
| `get_schedule_filters(schedule_id)` | 获取明细表过滤器 | schedule_id: str 明细表ID | 过滤器列表 |
| `get_schedule_sorting(schedule_id)` | 获取明细表排序设置 | schedule_id: str 明细表ID | 排序设置对象 |
| `get_schedule_formatting(schedule_id)` | 获取明细表格式设置 | schedule_id: str 明细表ID | 格式设置对象 |
| `get_schedule_appearance(schedule_id)` | 获取明细表外观设置 | schedule_id: str 明细表ID | 外观设置对象 |
| `get_schedule_grand_totals(schedule_id)` | 获取明细表总计设置 | schedule_id: str 明细表ID | 总计设置对象 |

### 8. 材质查询

| 方法名 | 描述 | 参数 | 返回值 |
|-------|------|------|-------|
| `get_all_materials()` | 获取所有材质 | 无 | 材质ID列表 |
| `get_material_properties(material_id)` | 获取材质属性 | material_id: str 材质ID | 属性字典 |
| `get_elements_by_material(material_id)` | 获取使用特定材质的元素 | material_id: str 材质ID | 元素ID列表 |
| `get_material_assets(material_id)` | 获取材质资源 | material_id: str 材质ID | 资源列表 |
| `get_material_appearance_asset(material_id)` | 获取材质外观资源 | material_id: str 材质ID | 外观资源对象 |
| `get_material_structural_asset(material_id)` | 获取材质结构资源 | material_id: str 材质ID | 结构资源对象 |
| `get_material_thermal_asset(material_id)` | 获取材质热工资源 | material_id: str 材质ID | 热工资源对象 |
| `get_material_asset_parameters(asset_id)` | 获取材质资源参数 | asset_id: str 资源ID | 参数字典 |

### 9. 族查询

| 方法名 | 描述 | 参数 | 返回值 |
|-------|------|------|-------|
| `get_all_families()` | 获取所有族 | 无 | 族ID列表 |
| `get_family_types(family_id)` | 获取族的所有类型 | family_id: str 族ID | 类型ID列表 |
| `get_family_parameters(family_id)` | 获取族参数 | family_id: str 族ID | 参数列表 |
| `get_family_category(family_id)` | 获取族类别 | family_id: str 族ID | 类别ID |
| `get_family_symbols(family_id)` | 获取族符号 | family_id: str 族ID | 符号列表 |
| `get_family_document(family_id)` | 获取族文档 | family_id: str 族ID | 族文档对象 |
| `get_family_parameters(family_id)` | 获取族参数 | family_id: str 族ID | 参数列表 |
| `get_family_type_parameters(type_id)` | 获取族类型参数 | type_id: str 类型ID | 参数列表 |
| `get_family_instances(family_id)` | 获取族实例 | family_id: str 族ID | 实例ID列表 |
| `get_family_geometry(family_id)` | 获取族几何信息 | family_id: str 族ID | 几何对象 |

### 10. 导入/链接查询

| 方法名 | 描述 | 参数 | 返回值 |
|-------|------|------|-------|
| `get_all_imports()` | 获取所有导入的CAD | 无 | 导入CAD ID列表 |
| `get_all_links()` | 获取所有链接模型 | 无 | 链接模型ID列表 |
| `get_linked_model_elements(link_id)` | 获取链接模型中的元素 | link_id: str 链接模型ID | 元素ID列表 |
| `get_imported_cad_properties(import_id)` | 获取导入CAD属性 | import_id: str 导入CAD ID | 属性字典 |
| `get_linked_model_properties(link_id)` | 获取链接模型属性 | link_id: str 链接模型ID | 属性字典 |
| `get_linked_model_path(link_id)` | 获取链接模型路径 | link_id: str 链接模型ID | 路径对象 |
| `get_imported_cad_path(import_id)` | 获取导入CAD路径 | import_id: str 导入CAD ID | 路径对象 |
| `get_all_revit_links()` | 获取所有Revit链接 | 无 | Revit链接ID列表 |
| `get_all_cad_links()` | 获取所有CAD链接 | 无 | CAD链接ID列表 |
| `get_all_point_clouds()` | 获取所有点云 | 无 | 点云ID列表 |

### 11. 项目设置查询

| 方法名 | 描述 | 参数 | 返回值 |
|-------|------|------|-------|
| `get_project_information()` | 获取项目信息 | 无 | 项目信息字典 |
| `get_project_units()` | 获取项目单位 | 无 | 单位设置对象 |
| `get_project_location()` | 获取项目位置 | 无 | 位置信息对象 |
| `get_project_site()` | 获取项目场地 | 无 | 场地信息对象 |
| `get_project_parameters()` | 获取项目参数 | 无 | 参数列表 |
| `get_project_standards()` | 获取项目标准 | 无 | 标准列表 |
| `get_project_views()` | 获取项目视图 | 无 | 视图列表 |
| `get_project_families()` | 获取项目族 | 无 | 族列表 |
| `get_project_materials()` | 获取项目材质 | 无 | 材质列表 |
| `get_project_workset_configuration()` | 获取工作集配置 | 无 | 工作集配置对象 |
| `get_project_collaboration_settings()` | 获取协作设置 | 无 | 协作设置对象 |

### 12. 注释和标记查询

| 方法名 | 描述 | 参数 | 返回值 |
|-------|------|------|-------|
| `get_all_annotations()` | 获取所有注释 | 无 | 注释ID列表 |
| `get_all_tags()` | 获取所有标记 | 无 | 标记ID列表 |
| `get_annotations_in_view(view_id)` | 获取视图中的注释 | view_id: str 视图ID | 注释ID列表 |
| `get_tags_in_view(view_id)` | 获取视图中的标记 | view_id: str 视图ID | 标记ID列表 |
| `get_tagged_elements(view_id)` | 获取视图中已标记的元素 | view_id: str 视图ID | 元素ID列表 |
| `get_element_tags(element_id)` | 获取元素的标记 | element_id: str 元素ID | 标记ID列表 |
| `get_annotation_types()` | 获取注释类型 | 无 | 注释类型列表 |
| `get_tag_types()` | 获取标记类型 | 无 | 标记类型列表 |

### 13. 尺寸标注查询

| 方法名 | 描述 | 参数 | 返回值 |
|-------|------|------|-------|
| `get_all_dimensions()` | 获取所有尺寸标注 | 无 | 尺寸标注ID列表 |
| `get_dimensions_in_view(view_id)` | 获取视图中的尺寸标注 | view_id: str 视图ID | 尺寸标注ID列表 |
| `get_dimension_references(dimension_id)` | 获取尺寸标注的引用 | dimension_id: str 尺寸标注ID | 引用列表 |
| `get_dimension_value(dimension_id)` | 获取尺寸标注值 | dimension_id: str 尺寸标注ID | 尺寸值 |
| `get_dimension_type(dimension_id)` | 获取尺寸标注类型 | dimension_id: str 尺寸标注ID | 类型ID |
| `get_dimension_text(dimension_id)` | 获取尺寸标注文本 | dimension_id: str 尺寸标注ID | 文本内容 |

### 14. 工作集和协作查询

| 方法名 | 描述 | 参数 | 返回值 |
|-------|------|------|-------|
| `get_all_worksets()` | 获取所有工作集 | 无 | 工作集ID列表 |
| `get_workset_elements(workset_id)` | 获取工作集中的元素 | workset_id: str 工作集ID | 元素ID列表 |
| `get_element_workset(element_id)` | 获取元素所属的工作集 | element_id: str 元素ID | 工作集ID |
| `get_workset_owner(workset_id)` | 获取工作集所有者 | workset_id: str 工作集ID | 所有者信息 |
| `get_worksharing_history()` | 获取工作共享历史 | 无 | 历史记录列表 |
| `get_worksharing_stats()` | 获取工作共享统计 | 无 | 统计信息字典 |
| `get_current_user()` | 获取当前用户 | 无 | 用户信息 |
| `get_central_model_path()` | 获取中心模型路径 | 无 | 路径对象 |
