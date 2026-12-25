set GEN_CLIENT=dotnet ..\Tools\Luban.ClientServer\Luban.ClientServer.dll

%GEN_CLIENT% -t ..\Templates -j cfg --generateonly --^
 -d ..\Defines\__client_root__.xml ^
 --input_data_dir ..\generate_files ^
 --output_data_dir ..\OutputSelect\lua ^
 --gen_types data_template ^
 --template:data:file lua ^
 -s client