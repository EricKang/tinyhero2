package {{x.namespace_with_top_module}};

{{~
    name = x.name
    key_type = x.key_ttype
    key_type1 =  x.key_ttype1
    key_type2 =  x.key_ttype2
    value_type =  x.value_ttype
~}}
import com.alibaba.fastjson2.JSON;

{{~if x.comment != '' ~}}
/**
 * {{x.escape_comment}}
 */
{{~end~}}
public final class {{name}} {
    {{~if x.is_map_table ~}}
    private final java.util.Map<{{java_box_define_type key_type}}, {{java_box_define_type value_type}}> _dataMap;
    private final java.util.List<{{java_box_define_type value_type}}> _dataList;
    
    public {{name}}(String __json__) {
        _dataMap = new java.util.HashMap<>();
		_dataList = JSON.parseArray(__json__, {{java_box_define_type value_type}}.class);
		
        for({{java_box_define_type value_type}} _e_ : _dataList) {
            _dataMap.put(_e_.{{x.index_field.convention_name}}, _e_);
        }
    }

    public java.util.Map<{{java_box_define_type key_type}}, {{java_box_define_type value_type}}> getDataMap() { return _dataMap; }
    public java.util.List<{{java_box_define_type value_type}}> getDataList() { return _dataList; }

    public {{java_box_define_type value_type}} get({{java_define_type key_type}} key) { return _dataMap.get(key); }
    {{~else~}}
    private final {{java_define_type value_type}} _data;

    public final {{java_define_type value_type}} data() { return _data; }

    public {{name}}(String __json__) {
        var array = JSON.parseArray(__json__, {{java_box_define_type value_type}}.class);
        int n = array.size();
        if (n != 1) {
            throw new RuntimeException("table mode=one, but size != 1");
        }
        _data = array.get(0);
    }


    {{~ for field in value_type.bean.hierarchy_export_fields ~}}
{{~if field.comment != '' ~}}
    /**
     * {{field.escape_comment}}
     */
{{~end~}}
     public {{java_define_type field.ctype}} {{field.convention_getter_name}}() { return _data.{{field.convention_name}}; }
    {{~end~}}

    {{~end~}}
}