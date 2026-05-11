# Revit Agent 全面功能设计

## 手脚功能（Action Methods）

### 1. 元素创建

| 方法名                                                                 | 描述             | 参数                                                                                                                                  | 返回值         |
| ---------------------------------------------------------------------- | ---------------- | ------------------------------------------------------------------------------------------------------------------------------------- | -------------- |
| `create_wall(start_point, end_point, height, type_id, level_id)`       | 创建墙           | start_point: Point 起点<br>end_point: Point 终点<br>height: float 高度<br>type_id: str 类型ID<br>level_id: str 标高ID                 | 墙ID           |
| `create_floor(sketch_lines, type_id, level_id)`                        | 创建楼板         | sketch_lines: List[Line] 轮廓线<br>type_id: str 类型ID<br>level_id: str 标高ID                                                        | 楼板ID         |
| `create_roof(sketch_lines, type_id, level_id)`                         | 创建屋顶         | sketch_lines: List[Line] 轮廓线<br>type_id: str 类型ID<br>level_id: str 标高ID                                                        | 屋顶ID         |
| `create_column(location, height, type_id, level_id)`                   | 创建柱           | location: Point 位置<br>height: float 高度<br>type_id: str 类型ID<br>level_id: str 标高ID                                             | 柱ID           |
| `create_beam(start_point, end_point, type_id, level_id)`               | 创建梁           | start_point: Point 起点<br>end_point: Point 终点<br>type_id: str 类型ID<br>level_id: str 标高ID                                       | 梁ID           |
| `create_door(host_wall_id, location, type_id)`                         | 在墙上创建门     | host_wall_id: str 墙体ID<br>location: Point 位置<br>type_id: str 类型ID                                                               | 门ID           |
| `create_window(host_wall_id, location, type_id)`                       | 在墙上创建窗     | host_wall_id: str 墙体ID<br>location: Point 位置<br>type_id: str 类型ID                                                               | 窗ID           |
| `create_room(boundary_lines, level_id)`                                | 创建房间         | boundary_lines: List[Line] 边界线<br>level_id: str 标高ID                                                                             | 房间ID         |
| `create_space(boundary_lines, level_id)`                               | 创建空间         | boundary_lines: List[Line] 边界线<br>level_id: str 标高ID                                                                             | 空间ID         |
| `create_furniture(location, type_id, level_id)`                        | 创建家具         | location: Point 位置<br>type_id: str 类型ID<br>level_id: str 标高ID                                                                   | 家具ID         |
| `create_annotation(location, text, type_id, view_id)`                  | 创建注释         | location: Point 位置<br>text: str 文本内容<br>type_id: str 类型ID<br>view_id: str 视图ID                                              | 注释ID         |
| `create_dimension(references, location, view_id)`                      | 创建尺寸标注     | references: List[Reference] 引用列表<br>location: Point 位置<br>view_id: str 视图ID                                                   | 尺寸标注ID     |
| `create_stair(run_lines, riser_count, tread_depth, type_id, level_id)` | 创建楼梯         | run_lines: List[Line] 梯段线<br>riser_count: int 踏步数<br>tread_depth: float 踏步深度<br>type_id: str 类型ID<br>level_id: str 标高ID | 楼梯ID         |
| `create_railings(path, type_id, level_id)`                             | 创建栏杆         | path: Curve 路径<br>type_id: str 类型ID<br>level_id: str 标高ID                                                                       | 栏杆ID         |
| `create_ceiling(sketch_lines, type_id, level_id)`                      | 创建天花板       | sketch_lines: List[Line] 轮廓线<br>type_id: str 类型ID<br>level_id: str 标高ID                                                        | 天花板ID       |
| `create_foundation(foundation_type, location, type_id, level_id)`      | 创建基础         | foundation_type: str 基础类型<br>location: Point 位置<br>type_id: str 类型ID<br>level_id: str 标高ID                                  | 基础ID         |
| `create_pipe(start_point, end_point, diameter, type_id, level_id)`     | 创建管道         | start_point: Point 起点<br>end_point: Point 终点<br>diameter: float 直径<br>type_id: str 类型ID<br>level_id: str 标高ID               | 管道ID         |
| `create_duct(start_point, end_point, size, type_id, level_id)`         | 创建风管         | start_point: Point 起点<br>end_point: Point 终点<br>size: float 尺寸<br>type_id: str 类型ID<br>level_id: str 标高ID                   | 风管ID         |
| `create_cable_tray(start_point, end_point, width, type_id, level_id)`  | 创建电缆桥架     | start_point: Point 起点<br>end_point: Point 终点<br>width: float 宽度<br>type_id: str 类型ID<br>level_id: str 标高ID                  | 电缆桥架ID     |
| `create_fitting(location, type_id, level_id)`                          | 创建管件         | location: Point 位置<br>type_id: str 类型ID<br>level_id: str 标高ID                                                                   | 管件ID         |
| `create_equipment(location, type_id, level_id)`                        | 创建设备         | location: Point 位置<br>type_id: str 类型ID<br>level_id: str 标高ID                                                                   | 设备ID         |
| `create_light_fixture(location, type_id, level_id)`                    | 创建灯具         | location: Point 位置<br>type_id: str 类型ID<br>level_id: str 标高ID                                                                   | 灯具ID         |
| `create_fire_alarm_device(location, type_id, level_id)`                | 创建火灾报警设备 | location: Point 位置<br>type_id: str 类型ID<br>level_id: str 标高ID                                                                   | 火灾报警设备ID |
| `create_accessory(location, type_id, level_id)`                        | 创建附件         | location: Point 位置<br>type_id: str 类型ID<br>level_id: str 标高ID                                                                   | 附件ID         |
| `create_tag(element_id, location, type_id, view_id)`                   | 创建标记         | element_id: str 元素ID<br>location: Point 位置<br>type_id: str 类型ID<br>view_id: str 视图ID                                          | 标记ID         |
| `create_area(boundary_lines, level_id)`                                | 创建面积         | boundary_lines: List[Line] 边界线<br>level_id: str 标高ID                                                                             | 面积ID         |
| `create_group(element_ids, name)`                                      | 创建组           | element_ids: List[str] 元素ID列表<br>name: str 组名称                                                                                 | 组ID           |

### 2. 元素修改

| 方法名                                                         | 描述             | 参数                                                                            | 返回值       |
| -------------------------------------------------------------- | ---------------- | ------------------------------------------------------------------------------- | ------------ |
| `modify_element_parameter(element_id, parameter_name, value)`  | 修改元素参数     | element_id: str 元素ID<br>parameter_name: str 参数名称<br>value: Any 参数值     | 布尔值       |
| `modify_element_parameters(element_id, parameters_dict)`       | 批量修改元素参数 | element_id: str 元素ID<br>parameters_dict: Dict[str, Any] 参数字典              | 布尔值       |
| `move_element(element_id, new_location)`                       | 移动元素         | element_id: str 元素ID<br>new_location: Point 新位置                            | 布尔值       |
| `move_elements(element_ids, new_location)`                     | 批量移动元素     | element_ids: List[str] 元素ID列表<br>new_location: Point 新位置                 | 布尔值       |
| `rotate_element(element_id, axis, angle)`                      | 旋转元素         | element_id: str 元素ID<br>axis: Line 旋转轴<br>angle: float 旋转角度            | 布尔值       |
| `rotate_elements(element_ids, axis, angle)`                    | 批量旋转元素     | element_ids: List[str] 元素ID列表<br>axis: Line 旋转轴<br>angle: float 旋转角度 | 布尔值       |
| `scale_element(element_id, scale_factor)`                      | 缩放元素         | element_id: str 元素ID<br>scale_factor: float 缩放因子                          | 布尔值       |
| `mirror_element(element_id, mirror_plane)`                     | 镜像元素         | element_id: str 元素ID<br>mirror_plane: Plane 镜像平面                          | 布尔值       |
| `copy_element(element_id, new_location)`                       | 复制元素         | element_id: str 元素ID<br>new_location: Point 新位置                            | 新元素ID     |
| `copy_elements(element_ids, new_location)`                     | 批量复制元素     | element_ids: List[str] 元素ID列表<br>new_location: Point 新位置                 | 新元素ID列表 |
| `array_element(element_id, array_vector, count)`               | 阵列元素         | element_id: str 元素ID<br>array_vector: Vector 阵列向量<br>count: int 阵列数量  | 新元素ID列表 |
| `stretch_element(element_id, stretch_vector)`                  | 拉伸元素         | element_id: str 元素ID<br>stretch_vector: Vector 拉伸向量                       | 布尔值       |
| `modify_element_geometry(element_id, new_geometry)`            | 修改元素几何形状 | element_id: str 元素ID<br>new_geometry: Geometry 新几何形状                     | 布尔值       |
| `modify_element_location(element_id, new_location)`            | 修改元素位置     | element_id: str 元素ID<br>new_location: Point 新位置                            | 布尔值       |
| `modify_element_rotation(element_id, new_angle)`               | 修改元素旋转角度 | element_id: str 元素ID<br>new_angle: float 新旋转角度                           | 布尔值       |
| `modify_element_type(element_id, new_type_id)`                 | 修改元素类型     | element_id: str 元素ID<br>new_type_id: str 新类型ID                             | 布尔值       |
| `modify_element_level(element_id, new_level_id)`               | 修改元素标高     | element_id: str 元素ID<br>new_level_id: str 新标高ID                            | 布尔值       |
| `modify_element_structure(element_id, new_structure)`          | 修改元素结构     | element_id: str 元素ID<br>new_structure: Structure 新结构                       | 布尔值       |
| `modify_element_material(element_id, material_id, face_index)` | 修改元素材质     | element_id: str 元素ID<br>material_id: str 材质ID<br>face_index: int 面索引     | 布尔值       |
| `modify_element_visibility(element_id, view_id, visible)`      | 修改元素可见性   | element_id: str 元素ID<br>view_id: str 视图ID<br>visible: bool 是否可见         | 布尔值       |
| `modify_element_phase_created(element_id, phase_id)`           | 修改元素创建阶段 | element_id: str 元素ID<br>phase_id: str 阶段ID                                  | 布尔值       |
| `modify_element_phase_demolished(element_id, phase_id)`        | 修改元素拆除阶段 | element_id: str 元素ID<br>phase_id: str 阶段ID                                  | 布尔值       |

### 3. 元素删除

| 方法名                                              | 描述             | 参数                                                  | 返回值 |
| --------------------------------------------------- | ---------------- | ----------------------------------------------------- | ------ |
| `delete_element(element_id)`                        | 删除元素         | element_id: str 元素ID                                | 布尔值 |
| `delete_elements(element_ids)`                      | 批量删除元素     | element_ids: List[str] 元素ID列表                     | 布尔值 |
| `delete_elements_by_filter(filter_criteria)`        | 按条件删除元素   | filter_criteria: Dict 过滤条件                        | 布尔值 |
| `delete_elements_in_view(view_id, filter_criteria)` | 删除视图中的元素 | view_id: str 视图ID<br>filter_criteria: Dict 过滤条件 | 布尔值 |
| `delete_unused_elements()`                          | 删除未使用的元素 | 无                                                    | 布尔值 |
| `delete_elements_by_category(category_id)`          | 按类别删除元素   | category_id: str 类别ID                               | 布尔值 |
| `delete_elements_by_type(type_id)`                  | 按类型删除元素   | type_id: str 类型ID                                   | 布尔值 |

### 4. 视图操作

| 方法名                                                  | 描述             | 参数                                                                          | 返回值   |
| ------------------------------------------------------- | ---------------- | ----------------------------------------------------------------------------- | -------- |
| `create_view(view_type, name, level_id)`                | 创建新视图       | view_type: str 视图类型<br>name: str 视图名称<br>level_id: str 标高ID         | 视图ID   |
| `duplicate_view(view_id, duplicate_type)`               | 复制视图         | view_id: str 视图ID<br>duplicate_type: str 复制类型                           | 新视图ID |
| `modify_view_properties(view_id, properties)`           | 修改视图属性     | view_id: str 视图ID<br>properties: Dict[str, Any] 属性字典                    | 布尔值   |
| `set_current_view(view_id)`                             | 设置当前视图     | view_id: str 视图ID                                                           | 布尔值   |
| `apply_view_template(view_id, template_id)`             | 应用视图样板     | view_id: str 视图ID<br>template_id: str 样板ID                                | 布尔值   |
| `create_view_filter(view_id, filter_name, criteria)`    | 创建视图过滤器   | view_id: str 视图ID<br>filter_name: str 过滤器名称<br>criteria: Dict 过滤条件 | 过滤器ID |
| `modify_view_crop(view_id, crop_box)`                   | 修改视图裁剪     | view_id: str 视图ID<br>crop_box: Bounds 裁剪框                                | 布尔值   |
| `zoom_to_element(element_id)`                           | 缩放到元素       | element_id: str 元素ID                                                        | 布尔值   |
| `zoom_to_elements(element_ids)`                         | 缩放到多个元素   | element_ids: List[str] 元素ID列表                                             | 布尔值   |
| `zoom_to_bounds(bounds)`                                | 缩放到边界       | bounds: Bounds 边界框                                                         | 布尔值   |
| `delete_view(view_id)`                                  | 删除视图         | view_id: str 视图ID                                                           | 布尔值   |
| `rename_view(view_id, new_name)`                        | 重命名视图       | view_id: str 视图ID<br>new_name: str 新名称                                   | 布尔值   |
| `create_view_template(name, base_view_id)`              | 创建视图样板     | name: str 样板名称<br>base_view_id: str 基础视图ID                            | 样板ID   |
| `modify_view_range(view_id, view_range)`                | 修改视图范围     | view_id: str 视图ID<br>view_range: ViewRange 视图范围                         | 布尔值   |
| `modify_view_visibility(view_id, category_id, visible)` | 修改视图可见性   | view_id: str 视图ID<br>category_id: str 类别ID<br>visible: bool 是否可见      | 布尔值   |
| `modify_view_scale(view_id, scale)`                     | 修改视图比例     | view_id: str 视图ID<br>scale: int 比例                                        | 布尔值   |
| `modify_view_detailing(view_id, detailing_level)`       | 修改视图详细程度 | view_id: str 视图ID<br>detailing_level: str 详细程度                          | 布尔值   |
| `modify_view_phase(view_id, phase_id)`                  | 修改视图阶段     | view_id: str 视图ID<br>phase_id: str 阶段ID                                   | 布尔值   |
| `publish_view(view_id, options)`                        | 发布视图         | view_id: str 视图ID<br>options: Dict 发布选项                                 | 布尔值   |

### 5. 模型操作

| 方法名                                             | 描述           | 参数                                                                                                   | 返回值 |
| -------------------------------------------------- | -------------- | ------------------------------------------------------------------------------------------------------ | ------ |
| `save_model()`                                     | 保存模型       | 无                                                                                                     | 布尔值 |
| `save_model_as(file_path)`                         | 另存为模型     | file_path: str 文件路径                                                                                | 布尔值 |
| `export_model(format, path, options)`              | 导出模型       | format: str 导出格式<br>path: str 导出路径<br>options: Dict 导出选项                                   | 布尔值 |
| `import_model(format, path, options)`              | 导入模型       | format: str 导入格式<br>path: str 导入路径<br>options: Dict 导入选项                                   | 导入ID |
| `link_model(file_path, options)`                   | 链接模型       | file_path: str 文件路径<br>options: Dict 链接选项                                                      | 链接ID |
| `unlink_model(link_id)`                            | 取消链接模型   | link_id: str 链接ID                                                                                    | 布尔值 |
| `purge_unused()`                                   | 清理未使用项   | 无                                                                                                     | 布尔值 |
| `audit_model()`                                    | 审计模型       | 无                                                                                                     | 布尔值 |
| `compact_model()`                                  | 压缩模型       | 无                                                                                                     | 布尔值 |
| `recover_model()`                                  | 恢复模型       | 无                                                                                                     | 布尔值 |
| `upgrade_model()`                                  | 升级模型       | 无                                                                                                     | 布尔值 |
| `detach_model()`                                   | 分离模型       | 无                                                                                                     | 布尔值 |
| `relinquish_all()`                                 | 放弃所有权限   | 无                                                                                                     | 布尔值 |
| `synchronize_with_central(options)`                | 与中心文件同步 | options: Dict 同步选项                                                                                 | 布尔值 |
| `export_elements(elements, format, path, options)` | 导出元素       | elements: List[str] 元素ID列表<br>format: str 导出格式<br>path: str 导出路径<br>options: Dict 导出选项 | 布尔值 |
| `import_cad(file_path, options)`                   | 导入CAD        | file_path: str 文件路径<br>options: Dict 导入选项                                                      | 导入ID |
| `export_cad(view_id, format, path, options)`       | 导出CAD        | view_id: str 视图ID<br>format: str 导出格式<br>path: str 导出路径<br>options: Dict 导出选项            | 布尔值 |
| `export_ifc(format, path, options)`                | 导出IFC        | format: str 导出格式<br>path: str 导出路径<br>options: Dict 导出选项                                   | 布尔值 |
| `export_nwc(format, path, options)`                | 导出NWC        | format: str 导出格式<br>path: str 导出路径<br>options: Dict 导出选项                                   | 布尔值 |

### 6. 选择操作

| 方法名                                        | 描述                 | 参数                                 | 返回值 |
| --------------------------------------------- | -------------------- | ------------------------------------ | ------ |
| `select_element(element_id)`                  | 选择元素             | element_id: str 元素ID               | 布尔值 |
| `select_elements(element_ids)`                | 批量选择元素         | element_ids: List[str] 元素ID列表    | 布尔值 |
| `deselect_all()`                              | 取消所有选择         | 无                                   | 布尔值 |
| `deselect_element(element_id)`                | 取消选择特定元素     | element_id: str 元素ID               | 布尔值 |
| `select_elements_by_filter(filter_criteria)`  | 按条件选择元素       | filter_criteria: Dict 过滤条件       | 布尔值 |
| `select_elements_by_category(category_id)`    | 按类别选择元素       | category_id: str 类别ID              | 布尔值 |
| `select_elements_by_type(type_id)`            | 按类型选择元素       | type_id: str 类型ID                  | 布尔值 |
| `select_elements_by_box(bounding_box)`        | 按框选择元素         | bounding_box: Bounds 边界框          | 布尔值 |
| `select_elements_by_window(p1, p2)`           | 按窗口选择元素       | p1: Point 第一点<br>p2: Point 第二点 | 布尔值 |
| `select_elements_by_intersection(element_id)` | 选择与元素相交的元素 | element_id: str 元素ID               | 布尔值 |

### 7. 几何操作

| 方法名                                                           | 描述         | 参数                                                                                           | 返回值   |
| ---------------------------------------------------------------- | ------------ | ---------------------------------------------------------------------------------------------- | -------- |
| `join_elements(element_id1, element_id2)`                        | 连接元素     | element_id1: str 元素1 ID<br>element_id2: str 元素2 ID                                         | 布尔值   |
| `unjoin_elements(element_id1, element_id2)`                      | 取消连接元素 | element_id1: str 元素1 ID<br>element_id2: str 元素2 ID                                         | 布尔值   |
| `cut_elements(cutting_id, cut_id)`                               | 剪切元素     | cutting_id: str 剪切元素ID<br>cut_id: str 被剪切元素ID                                         | 布尔值   |
| `uncut_elements(cutting_id, cut_id)`                             | 取消剪切元素 | cutting_id: str 剪切元素ID<br>cut_id: str 被剪切元素ID                                         | 布尔值   |
| `split_element(element_id, split_point)`                         | 分割元素     | element_id: str 元素ID<br>split_point: Point 分割点                                            | 新元素ID |
| `merge_elements(element_ids)`                                    | 合并元素     | element_ids: List[str] 元素ID列表                                                              | 新元素ID |
| `align_elements(element_id1, element_id2, alignment_type)`       | 对齐元素     | element_id1: str 元素1 ID<br>element_id2: str 元素2 ID<br>alignment_type: str 对齐类型         | 布尔值   |
| `distribute_elements(element_ids, direction, distribution_type)` | 分布元素     | element_ids: List[str] 元素ID列表<br>direction: Vector 方向<br>distribution_type: str 分布类型 | 布尔值   |
| `trim_element(element_id, trim_to_element_id)`                   | 修剪元素     | element_id: str 要修剪的元素ID<br>trim_to_element_id: str 修剪到的元素ID                       | 布尔值   |
| `extend_element(element_id, extend_to_element_id)`               | 延伸元素     | element_id: str 要延伸的元素ID<br>extend_to_element_id: str 延伸到的元素ID                     | 布尔值   |

### 8. 材质操作

| 方法名                                                         | 描述             | 参数                                                                        | 返回值   |
| -------------------------------------------------------------- | ---------------- | --------------------------------------------------------------------------- | -------- |
| `create_material(name)`                                        | 创建材质         | name: str 材质名称                                                          | 材质ID   |
| `modify_material_properties(material_id, properties)`          | 修改材质属性     | material_id: str 材质ID<br>properties: Dict[str, Any] 属性字典              | 布尔值   |
| `assign_material(element_id, material_id)`                     | 为元素分配材质   | element_id: str 元素ID<br>material_id: str 材质ID                           | 布尔值   |
| `delete_material(material_id)`                                 | 删除材质         | material_id: str 材质ID                                                     | 布尔值   |
| `duplicate_material(material_id, new_name)`                    | 复制材质         | material_id: str 材质ID<br>new_name: str 新材质名称                         | 新材质ID |
| `import_material_from_library(library_path, material_name)`    | 从库中导入材质   | library_path: str 库路径<br>material_name: str 材质名称                     | 材质ID   |
| `export_material_to_library(material_id, library_path)`        | 导出材质到库     | material_id: str 材质ID<br>library_path: str 库路径                         | 布尔值   |
| `assign_material_by_face(element_id, material_id, face_index)` | 为元素面分配材质 | element_id: str 元素ID<br>material_id: str 材质ID<br>face_index: int 面索引 | 布尔值   |

### 9. 族操作

| 方法名                                                      | 描述       | 参数                                                                                  | 返回值     |
| ----------------------------------------------------------- | ---------- | ------------------------------------------------------------------------------------- | ---------- |
| `load_family(file_path)`                                    | 加载族     | file_path: str 文件路径                                                               | 族ID       |
| `create_family(name, template_path)`                        | 创建族     | name: str 族名称<br>template_path: str 模板路径                                       | 族ID       |
| `modify_family_parameter(family_id, parameter_name, value)` | 修改族参数 | family_id: str 族ID<br>parameter_name: str 参数名称<br>value: Any 参数值              | 布尔值     |
| `delete_family(family_id)`                                  | 删除族     | family_id: str 族ID                                                                   | 布尔值     |
| `edit_family(family_id)`                                    | 编辑族     | family_id: str 族ID                                                                   | 族文档对象 |
| `save_family(family_id, file_path)`                         | 保存族     | family_id: str 族ID<br>file_path: str 文件路径                                        | 布尔值     |
| `create_family_type(family_id, type_name, parameters)`      | 创建族类型 | family_id: str 族ID<br>type_name: str 类型名称<br>parameters: Dict[str, Any] 参数字典 | 类型ID     |
| `delete_family_type(type_id)`                               | 删除族类型 | type_id: str 类型ID                                                                   | 布尔值     |
| `duplicate_family_type(type_id, new_name)`                  | 复制族类型 | type_id: str 类型ID<br>new_name: str 新类型名称                                       | 新类型ID   |

### 10. 明细表操作

| 方法名                                                | 描述             | 参数                                                                    | 返回值   |
| ----------------------------------------------------- | ---------------- | ----------------------------------------------------------------------- | -------- |
| `create_schedule(category_id, name)`                  | 创建明细表       | category_id: str 类别ID<br>name: str 明细表名称                         | 明细表ID |
| `modify_schedule_fields(schedule_id, fields)`         | 修改明细表字段   | schedule_id: str 明细表ID<br>fields: List[Field] 字段列表               | 布尔值   |
| `modify_schedule_filters(schedule_id, filters)`       | 修改明细表过滤器 | schedule_id: str 明细表ID<br>filters: List[Filter] 过滤器列表           | 布尔值   |
| `export_schedule(schedule_id, format, path)`          | 导出明细表       | schedule_id: str 明细表ID<br>format: str 导出格式<br>path: str 导出路径 | 布尔值   |
| `delete_schedule(schedule_id)`                        | 删除明细表       | schedule_id: str 明细表ID                                               | 布尔值   |
| `rename_schedule(schedule_id, new_name)`              | 重命名明细表     | schedule_id: str 明细表ID<br>new_name: str 新名称                       | 布尔值   |
| `modify_schedule_sorting(schedule_id, sort_fields)`   | 修改明细表排序   | schedule_id: str 明细表ID<br>sort_fields: List[SortField] 排序字段列表  | 布尔值   |
| `modify_schedule_formatting(schedule_id, formatting)` | 修改明细表格式   | schedule_id: str 明细表ID<br>formatting: Dict[str, Any] 格式设置        | 布尔值   |

### 11. 标高和轴网操作

| 方法名                                                      | 描述           | 参数                                                             | 返回值     |
| ----------------------------------------------------------- | -------------- | ---------------------------------------------------------------- | ---------- |
| `create_level(name, elevation)`                             | 创建标高       | name: str 标高名称<br>elevation: float 标高高度                  | 标高ID     |
| `create_grid(line, name)`                                   | 创建轴网       | line: Line 轴网线<br>name: str 轴网名称                          | 轴网ID     |
| `modify_level_elevation(level_id, elevation)`               | 修改标高高度   | level_id: str 标高ID<br>elevation: float 新高度                  | 布尔值     |
| `modify_grid_location(grid_id, new_location)`               | 修改轴网位置   | grid_id: str 轴网ID<br>new_location: Line 新位置                 | 布尔值     |
| `delete_level(level_id)`                                    | 删除标高       | level_id: str 标高ID                                             | 布尔值     |
| `delete_grid(grid_id)`                                      | 删除轴网       | grid_id: str 轴网ID                                              | 布尔值     |
| `rename_level(level_id, new_name)`                          | 重命名标高     | level_id: str 标高ID<br>new_name: str 新名称                     | 布尔值     |
| `rename_grid(grid_id, new_name)`                            | 重命名轴网     | grid_id: str 轴网ID<br>new_name: str 新名称                      | 布尔值     |
| `create_grids_from_lines(lines, naming_pattern)`            | 从线创建轴网   | lines: List[Line] 线列表<br>naming_pattern: str 命名模式         | 轴网ID列表 |
| `create_levels_from_elevations(elevations, naming_pattern)` | 从高度创建标高 | elevations: List[float] 高度列表<br>naming_pattern: str 命名模式 | 标高ID列表 |

### 12. 阶段操作

| 方法名                                               | 描述             | 参数                                                             | 返回值   |
| ---------------------------------------------------- | ---------------- | ---------------------------------------------------------------- | -------- |
| `create_phase(name)`                                 | 创建阶段         | name: str 阶段名称                                               | 阶段ID   |
| `modify_phase_order(phase_ids)`                      | 修改阶段顺序     | phase_ids: List[str] 阶段ID列表                                  | 布尔值   |
| `set_element_phase_created(element_id, phase_id)`    | 设置元素创建阶段 | element_id: str 元素ID<br>phase_id: str 阶段ID                   | 布尔值   |
| `set_element_phase_demolished(element_id, phase_id)` | 设置元素拆除阶段 | element_id: str 元素ID<br>phase_id: str 阶段ID                   | 布尔值   |
| `delete_phase(phase_id)`                             | 删除阶段         | phase_id: str 阶段ID                                             | 布尔值   |
| `rename_phase(phase_id, new_name)`                   | 重命名阶段       | phase_id: str 阶段ID<br>new_name: str 新名称                     | 布尔值   |
| `create_phase_filter(name, filter_settings)`         | 创建阶段过滤器   | name: str 过滤器名称<br>filter_settings: Dict[str, Any] 过滤设置 | 过滤器ID |

### 13. 共享参数操作

| 方法名                                                          | 描述               | 参数                                                               | 返回值   |
| --------------------------------------------------------------- | ------------------ | ------------------------------------------------------------------ | -------- |
| `create_shared_parameter(name, type, group_name)`               | 创建共享参数       | name: str 参数名称<br>type: str 参数类型<br>group_name: str 组名称 | 参数GUID |
| `add_shared_parameter_to_category(parameter_guid, category_id)` | 向类别添加共享参数 | parameter_guid: str 参数GUID<br>category_id: str 类别ID            | 布尔值   |
| `delete_shared_parameter(parameter_guid)`                       | 删除共享参数       | parameter_guid: str 参数GUID                                       | 布尔值   |
| `import_shared_parameters(file_path)`                           | 导入共享参数       | file_path: str 文件路径                                            | 布尔值   |
| `export_shared_parameters(file_path)`                           | 导出共享参数       | file_path: str 文件路径                                            | 布尔值   |

### 14. 项目设置操作

| 方法名                                               | 描述         | 参数                                                                           | 返回值 |
| ---------------------------------------------------- | ------------ | ------------------------------------------------------------------------------ | ------ |
| `modify_project_information(properties)`             | 修改项目信息 | properties: Dict[str, Any] 项目信息字典                                        | 布尔值 |
| `modify_project_units(unit_settings)`                | 修改项目单位 | unit_settings: Dict[str, Any] 单位设置字典                                     | 布尔值 |
| `modify_project_location(location_settings)`         | 修改项目位置 | location_settings: Dict[str, Any] 位置设置字典                                 | 布尔值 |
| `create_project_parameter(name, type, category_ids)` | 创建项目参数 | name: str 参数名称<br>type: str 参数类型<br>category_ids: List[str] 类别ID列表 | 参数ID |
| `delete_project_parameter(parameter_id)`             | 删除项目参数 | parameter_id: str 参数ID                                                       | 布尔值 |
| `modify_project_standards(standards)`                | 修改项目标准 | standards: Dict[str, Any] 标准字典                                             | 布尔值 |

### 15. 工作集和协作操作

| 方法名                                                | 描述                   | 参数                                                          | 返回值   |
| ----------------------------------------------------- | ---------------------- | ------------------------------------------------------------- | -------- |
| `create_workset(name)`                                | 创建工作集             | name: str 工作集名称                                          | 工作集ID |
| `delete_workset(workset_id)`                          | 删除工作集             | workset_id: str 工作集ID                                      | 布尔值   |
| `rename_workset(workset_id, new_name)`                | 重命名工作集           | workset_id: str 工作集ID<br>new_name: str 新名称              | 布尔值   |
| `assign_element_to_workset(element_id, workset_id)`   | 将元素分配到工作集     | element_id: str 元素ID<br>workset_id: str 工作集ID            | 布尔值   |
| `assign_elements_to_workset(element_ids, workset_id)` | 批量将元素分配到工作集 | element_ids: List[str] 元素ID列表<br>workset_id: str 工作集ID | 布尔值   |
| `synchronize_with_central(options)`                   | 与中心文件同步         | options: Dict[str, Any] 同步选项                              | 布尔值   |
| `relinquish_workset(workset_id)`                      | 放弃工作集权限         | workset_id: str 工作集ID                                      | 布尔值   |
| `acquire_workset(workset_id)`                         | 获取工作集权限         | workset_id: str 工作集ID                                      | 布尔值   |
| `make_workset_editable(workset_id)`                   | 使工作集可编辑         | workset_id: str 工作集ID                                      | 布尔值   |

### 16. 组操作

| 方法名                                              | 描述           | 参数                                                    | 返回值 |
| --------------------------------------------------- | -------------- | ------------------------------------------------------- | ------ |
| `create_group(element_ids, name)`                   | 创建组         | element_ids: List[str] 元素ID列表<br>name: str 组名称   | 组ID   |
| `delete_group(group_id)`                            | 删除组         | group_id: str 组ID                                      | 布尔值 |
| `rename_group(group_id, new_name)`                  | 重命名组       | group_id: str 组ID<br>new_name: str 新名称              | 布尔值 |
| `add_elements_to_group(group_id, element_ids)`      | 向组添加元素   | group_id: str 组ID<br>element_ids: List[str] 元素ID列表 | 布尔值 |
| `remove_elements_from_group(group_id, element_ids)` | 从组中移除元素 | group_id: str 组ID<br>element_ids: List[str] 元素ID列表 | 布尔值 |
| `ungroup_elements(group_id)`                        | 取消组         | group_id: str 组ID                                      | 布尔值 |
| `duplicate_group(group_id, new_name)`               | 复制组         | group_id: str 组ID<br>new_name: str 新名称              | 新组ID |

### 17. 导入/链接操作

| 方法名                                   | 描述          | 参数                                                        | 返回值 |
| ---------------------------------------- | ------------- | ----------------------------------------------------------- | ------ |
| `import_cad(file_path, options)`         | 导入CAD       | file_path: str 文件路径<br>options: Dict[str, Any] 导入选项 | 导入ID |
| `link_cad(file_path, options)`           | 链接CAD       | file_path: str 文件路径<br>options: Dict[str, Any] 链接选项 | 链接ID |
| `link_revit(file_path, options)`         | 链接Revit模型 | file_path: str 文件路径<br>options: Dict[str, Any] 链接选项 | 链接ID |
| `import_point_cloud(file_path, options)` | 导入点云      | file_path: str 文件路径<br>options: Dict[str, Any] 导入选项 | 点云ID |
| `unload_link(link_id)`                   | 卸载链接      | link_id: str 链接ID                                         | 布尔值 |
| `reload_link(link_id)`                   | 重新加载链接  | link_id: str 链接ID                                         | 布尔值 |
| `remove_link(link_id)`                   | 移除链接      | link_id: str 链接ID                                         | 布尔值 |
| `bind_link(link_id)`                     | 绑定链接      | link_id: str 链接ID                                         | 布尔值 |
| `update_link_path(link_id, new_path)`    | 更新链接路径  | link_id: str 链接ID<br>new_path: str 新路径                 | 布尔值 |

### 18. 注释和标记操作

| 方法名                                                         | 描述         | 参数                                                                                     | 返回值     |
| -------------------------------------------------------------- | ------------ | ---------------------------------------------------------------------------------------- | ---------- |
| `create_text_note(location, text, type_id, view_id)`           | 创建文本注释 | location: Point 位置<br>text: str 文本内容<br>type_id: str 类型ID<br>view_id: str 视图ID | 文本注释ID |
| `create_marker(location, type_id, view_id)`                    | 创建标记     | location: Point 位置<br>type_id: str 类型ID<br>view_id: str 视图ID                       | 标记ID     |
| `create_symbolic_representation(location, symbol_id, view_id)` | 创建符号表示 | location: Point 位置<br>symbol_id: str 符号ID<br>view_id: str 视图ID                     | 符号表示ID |
| `modify_text_note(text_note_id, new_text)`                     | 修改文本注释 | text_note_id: str 文本注释ID<br>new_text: str 新文本内容                                 | 布尔值     |
| `delete_annotation(annotation_id)`                             | 删除注释     | annotation_id: str 注释ID                                                                | 布尔值     |
| `delete_tag(tag_id)`                                           | 删除标记     | tag_id: str 标记ID                                                                       | 布尔值     |
| `create_keynote(element_id, keynote_text, view_id)`            | 创建 keynote | element_id: str 元素ID<br>keynote_text: str keynote文本<br>view_id: str 视图ID           | keynote ID |

### 19. 尺寸标注操作

| 方法名                                                                                 | 描述             | 参数                                                                                                                                           | 返回值     |
| -------------------------------------------------------------------------------------- | ---------------- | ---------------------------------------------------------------------------------------------------------------------------------------------- | ---------- |
| `create_linear_dimension(start_point, end_point, dimension_line, references, view_id)` | 创建线性尺寸标注 | start_point: Point 起点<br>end_point: Point 终点<br>dimension_line: Line 尺寸线<br>references: List[Reference] 引用列表<br>view_id: str 视图ID | 尺寸标注ID |
| `create_angular_dimension(center_point, start_point, end_point, view_id)`              | 创建角度尺寸标注 | center_point: Point 中心点<br>start_point: Point 起点<br>end_point: Point 终点<br>view_id: str 视图ID                                          | 尺寸标注ID |
| `create_radial_dimension(center_point, end_point, view_id)`                            | 创建径向尺寸标注 | center_point: Point 中心点<br>end_point: Point 终点<br>view_id: str 视图ID                                                                     | 尺寸标注ID |
| `modify_dimension_value(dimension_id, new_value)`                                      | 修改尺寸标注值   | dimension_id: str 尺寸标注ID<br>new_value: float 新值                                                                                          | 布尔值     |
| `modify_dimension_text(dimension_id, new_text)`                                        | 修改尺寸标注文本 | dimension_id: str 尺寸标注ID<br>new_text: str 新文本                                                                                           | 布尔值     |
| `delete_dimension(dimension_id)`                                                       | 删除尺寸标注     | dimension_id: str 尺寸标注ID                                                                                                                   | 布尔值     |

### 20. 打印和导出操作

| 方法名                                                  | 描述     | 参数                                                                                                                 | 返回值 |
| ------------------------------------------------------- | -------- | -------------------------------------------------------------------------------------------------------------------- | ------ |
| `print_view(view_id, print_settings)`                   | 打印视图 | view_id: str 视图ID<br>print_settings: Dict[str, Any] 打印设置                                                       | 布尔值 |
| `print_sheet(sheet_id, print_settings)`                 | 打印图纸 | sheet_id: str 图纸ID<br>print_settings: Dict[str, Any] 打印设置                                                      | 布尔值 |
| `export_view(view_id, format, path, export_settings)`   | 导出视图 | view_id: str 视图ID<br>format: str 导出格式<br>path: str 导出路径<br>export_settings: Dict[str, Any] 导出设置        | 布尔值 |
| `export_sheet(sheet_id, format, path, export_settings)` | 导出图纸 | sheet_id: str 图纸ID<br>format: str 导出格式<br>path: str 导出路径<br>export_settings: Dict[str, Any] 导出设置       | 布尔值 |
| `export_model(format, path, export_settings)`           | 导出模型 | format: str 导出格式<br>path: str 导出路径<br>export_settings: Dict[str, Any] 导出设置                               | 布尔值 |
| `export_images(views, format, path, image_settings)`    | 导出图片 | views: List[str] 视图ID列表<br>format: str 图片格式<br>path: str 导出路径<br>image_settings: Dict[str, Any] 图片设置 | 布尔值 |
