set GEN_CLIENT=dotnet ..\Tools\Luban.ClientServer\Luban.ClientServer.dll

 
%GEN_CLIENT% -t ..\Templates -j cfg --^
 -d ..\Defines\__server_root__.xml ^
 --input_data_dir ..\generate_files ^
 --output_data_dir ..\OutputSelect\json ^
 --output_code_dir ..\OutputSelect\java_table ^
 --gen_types code_java_json,data_json ^
 -s server
 
 
 %GEN_CLIENT% -j cfg --^
 -d ..\Defines\__root__.xml ^
 --input_data_dir ..\generate_files ^
 --output_data_dir ..\OutputSelect\json ^
 --output_code_dir ..\OutputSelect\csharp_table ^
 --gen_types code_cs_unity_json,data_json ^
 -s client