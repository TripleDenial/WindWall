using System.Data.SqlClient;

namespace InstaLib.DatabaseUpdates
{
    public class Update_1_1_0_2 : DatabaseUpdate
    {
        public Update_1_1_0_2(int _currentVersion, SqlConnection _connection, string _dbName):
            base((1 << 24) + (1 << 16) + 2,
                _currentVersion, _connection, _dbName)
        {
        }

        protected override void InitSteps()
        {
            Steps.Add("USE [" + DatabaseName + "]");

            // add biometric data type to biometric table
            Steps.Add("ALTER TABLE skd.biometric ADD [type] tinyint NOT NULL CONSTRAINT DF_biometric_type DEFAULT 0;");

            // new table for identification devices types
            Steps.Add("CREATE TABLE [skd].[device_type] ([id] tinyint NOT NULL, [name] varchar(255) NULL ) ON [PRIMARY];");

            // add primaty key and get identification devices types table ready
            Steps.Add(@"
                ALTER TABLE skd.device_type ADD CONSTRAINT PK_device_type PRIMARY KEY CLUSTERED (id)
                    WITH (STATISTICS_NORECOMPUTE = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON) ON [PRIMARY];
                ALTER TABLE skd.device_type SET (LOCK_ESCALATION = TABLE);");

            // fill identification devices types table
            Steps.Add(@"
                INSERT INTO skd.device_type(id,[name]) VALUES(0,'-');
                INSERT INTO skd.device_type(id,[name]) VALUES (1,'Считыватель');
                INSERT INTO skd.device_type(id,[name]) VALUES (2,'Кнопка REX');
                INSERT INTO skd.device_type(id,[name]) VALUES (3,'Кодонаборная панель');
                INSERT INTO skd.device_type(id,[name]) VALUES (4,'Видеокамера ВИЗИРЬ');");

            // new table for identification devices interfaces
            Steps.Add("CREATE TABLE [skd].[device_interface] ([id] tinyint NOT NULL, [name] varchar(255) NULL) ON [PRIMARY];");

            // add primaty key for identification devices interfaces table
            Steps.Add(@"ALTER TABLE skd.device_interface ADD CONSTRAINT PK_device_interface PRIMARY KEY CLUSTERED (id)
                    WITH (STATISTICS_NORECOMPUTE = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON) ON [PRIMARY];");
            
            // fill identification devices interfaces table
            Steps.Add(@"
                INSERT INTO  skd.device_interface(id,[name]) VALUES(0,'RS485');
                INSERT INTO  skd.device_interface(id,[name]) VALUES(32,'Wiegand');
                INSERT INTO  skd.device_interface(id,[name]) VALUES(64,'Физический вход ИМС');
                INSERT INTO  skd.device_interface(id,[name]) VALUES(224,'Обработка АКД');");

            // new table for point lock types
            Steps.Add("CREATE TABLE [skd].[lock_type] ([id] tinyint NOT NULL, [name] varchar(255) NULL) ON [PRIMARY];");

            // add primaty key and get point lock types table ready
            Steps.Add(@"
                ALTER TABLE skd.lock_type ADD CONSTRAINT PK_lock_type PRIMARY KEY CLUSTERED (id)
                    WITH (STATISTICS_NORECOMPUTE = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON) ON [PRIMARY];
                ALTER TABLE skd.lock_type SET(LOCK_ESCALATION = TABLE);");

            // fill point lock types table
            Steps.Add(@"
                INSERT INTO  skd.lock_type(id,[name]) VALUES (0,'-');
                INSERT INTO  skd.lock_type(id,[name]) VALUES(1,'Геркон');
                INSERT INTO  skd.lock_type(id,[name]) VALUES(2,'EL 513');
                INSERT INTO  skd.lock_type(id,[name]) VALUES(3,'EL 582');
                INSERT INTO  skd.lock_type(id,[name]) VALUES(4,'Турникет');
                INSERT INTO  skd.lock_type(id,[name]) VALUES(129,'Геркон с охраной');
                INSERT INTO  skd.lock_type(id,[name]) VALUES(130,'EL 513 с охраной');
                INSERT INTO  skd.lock_type(id,[name]) VALUES(131,'EL 582 с охраной');");

            // expand points table with new fields
            Steps.Add(@"
                ALTER TABLE skd.point ADD lock_type_id tinyint NOT NULL CONSTRAINT DF_lock_type_id DEFAULT 0,
                    devices binary(1) NOT NULL CONSTRAINT DF_point_devices DEFAULT 0,
                    directions binary(1) NOT NULL CONSTRAINT DF_point_directions DEFAULT 0,
                    devices_type binary(8) NOT NULL CONSTRAINT DF_point_devices_type DEFAULT 0,
                    devices_protocol binary(8) NOT NULL CONSTRAINT DF_point_devices_protocol DEFAULT 0,
                    devices_address binary(8) NOT NULL CONSTRAINT DF_point_devices_address DEFAULT 0;");

            // link points and lock types tables
            Steps.Add(@"ALTER TABLE skd.point ADD CONSTRAINT FK_point_lock_type
                FOREIGN KEY (lock_type_id) REFERENCES skd.lock_type(id) ON UPDATE NO ACTION ON DELETE NO ACTION;");

            // transform existing data in points table to modern form
            Steps.Add(@"
                UPDATE [skd].[point] SET [devices] = [readers_used] + 4,
                    [lock_type_id] = [lock_type],
                    [directions] = [readers_direction] - 128 + 4,
                    [devices_type] = CAST((65536*2 + ([readers_used]/2) * 256 + ([readers_used]%2) * 1) AS BINARY(8)),
                    [devices_protocol] = CAST(([protocol_1] + [protocol_2]*256 + 65536) AS BINARY(8)),
                    [devices_address] = CAST((([readers_used]/2) * 33 * 256 + ([readers_used]%2) * 32 + 64 * 65536 ) AS BINARY(8))
                WHERE [readers_direction] > 127;
                UPDATE [skd].[point] SET [devices] = [readers_used],
                    [lock_type_id] = [lock_type],
                    [directions] = [readers_direction],
                    [devices_type] = CAST((([readers_used]/2) * 256 + ([readers_used]%2) * 1) AS BINARY(8)),
                    [devices_protocol] = CAST(([protocol_1] + [protocol_2]*256) AS BINARY(8)),
                    [devices_address] = CAST((([readers_used]/2) * 33 * 256 + ([readers_used]%2) * 32 ) AS BINARY(8))
                WHERE [readers_direction] < 128;");

            // delete obsolete fields and links of points table
            Steps.Add(@"ALTER TABLE skd.point DROP CONSTRAINT DF_point_readers_used;
                ALTER TABLE skd.point DROP CONSTRAINT DF_point_readers_direction;
                ALTER TABLE skd.point DROP CONSTRAINT DF_point_protocol_1;
                ALTER TABLE skd.point DROP CONSTRAINT DF_point_protocol_2;
                ALTER TABLE skd.point DROP CONSTRAINT DF_point_protocol_3;
                ALTER TABLE skd.point DROP CONSTRAINT FK_point_point_type;
                ALTER TABLE skd.point DROP COLUMN point_type_id, readers_used, readers_direction, protocol_1, protocol_2, protocol_3, lock_type;
                ALTER TABLE skd.point SET (LOCK_ESCALATION = TABLE);");

            // delete obsolete point types table
            Steps.Add("DROP TABLE [skd].[point_type];");

            // add new fields to controller template table
            Steps.Add(@"ALTER TABLE skd.template_controller ADD vizir_ip binary(4) NULL, vizir_port smallint NULL;
                ALTER TABLE skd.template_controller SET(LOCK_ESCALATION = TABLE);");

            // add new translations to dictionary
            Steps.Add(@"
                INSERT INTO [AspectSKD].[skd].[dictionary] (en,ru)
	                VALUES ('Verification - OK - Granted'
	                ,'Верификация успешна - доступ разрешён');
                INSERT INTO [AspectSKD].[skd].[dictionary] (en,ru)
	                VALUES ('Successful verification of $%%$ $%%$ $%%$ at $%%$, access granted.'
		                ,'Верификация успешно пройдена для $%%$ $%%$ $%%$ при проходе через $%%$, доступ разрешён.');
                INSERT INTO [AspectSKD].[skd].[dictionary] (en,ru)
	                VALUES ('Verification - OK - Denied'
		                ,'Верификация успешна - доступ запрещён');
                INSERT INTO [AspectSKD].[skd].[dictionary] (en,ru)
	                VALUES ('Successful verification of $%%$ $%%$ $%%$ at $%%$, access denied.'
		                ,'Верификация успешно пройдена для $%%$ $%%$ $%%$ при проходе через $%%$, доступ запрещён.');
                INSERT INTO [AspectSKD].[skd].[dictionary] (en,ru)
	                VALUES ('Verification - OK - Failed'
		                ,'Верификация провалена - несоответствие');
                INSERT INTO [AspectSKD].[skd].[dictionary] (en,ru)
	                VALUES ('Verification failed for $%%$ $%%$ $%%$ at $%%$.'
		                ,'Верификация провалена для $%%$ $%%$ $%%$ при проходе через $%%$.');
                INSERT INTO [AspectSKD].[skd].[dictionary] (en,ru)
	                VALUES ('Verification - OK - NotFound'
		                ,'Верификация провалена - нет данных');
                INSERT INTO [AspectSKD].[skd].[dictionary] (en,ru)
	                VALUES ('Biometric data not found for $%%$ $%%$ $%%$ at $%%$.'
		                ,'Идентификационные данные не обнаружены для $%%$ $%%$ $%%$ при проходе через $%%$.');
                INSERT INTO [AspectSKD].[skd].[dictionary] (en,ru)
	                VALUES ('Verification - NotFound'
		                ,'Верификация провалена - устройство не обнаружено');
                INSERT INTO [AspectSKD].[skd].[dictionary] (en,ru)
	                VALUES ('Identification device not found for point $%%$ request of biometric data verification.'
		                ,'Идентификационное устройство не обнаружено при проходе через $%%$.');
                INSERT INTO [AspectSKD].[skd].[dictionary] (en,ru)
	                VALUES ('Verification - InternalError'
		                ,'Верификация провалена - ошибка сервера');
                INSERT INTO [AspectSKD].[skd].[dictionary] (en,ru)
	                VALUES ('Internal server error for point $%%$ request of biometric data verification.'
		                ,'Внутренняя ошибка сервера идентификации при проходе через $%%$.');
                INSERT INTO [AspectSKD].[skd].[dictionary] (en,ru)
	                VALUES ('Verification - NoConnection'
		                ,'Верификация провалена - нет соединения');
                INSERT INTO [AspectSKD].[skd].[dictionary] (en,ru)
	                VALUES ('No connection with server for point $%%$ request of biometric data verification.'
		                ,'Нет соединения с сервером идентификации при проходе через $%%$.');
                INSERT INTO [AspectSKD].[skd].[dictionary] (en,ru)
	                VALUES ('Points list transfer - OK'
		                ,'Передача списка ТД - выполнено');
                INSERT INTO [AspectSKD].[skd].[dictionary] (en,ru)
	                VALUES ('Points list transfer successful for controller $%%$.'
		                ,'$%%$ успешно передачл список ТД серверу идентификации.');
                INSERT INTO [AspectSKD].[skd].[dictionary] (en,ru)
	                VALUES ('Points list transfer - InternalError'
		                ,'Передача списка ТД - ошибка');
                INSERT INTO [AspectSKD].[skd].[dictionary] (en,ru)
	                VALUES ('Internal server error for controller $%%$ points list transfer.'
		                ,'Внутренняя ошибка сервер идентификации при передаче списка ТД $%%$');
                INSERT INTO [AspectSKD].[skd].[dictionary] (en,ru)
	                VALUES ('Points list transfer - NoConnection'
		                ,'Передача списка ТД - нет соединения');
                INSERT INTO [AspectSKD].[skd].[dictionary] (en,ru)
	                VALUES ('No connection with server for controller $%%$ points list transfer.'
		                ,'Нет соединения с сервером идентификации при попытке передачи списка ТД $%%$.');
                INSERT INTO [AspectSKD].[skd].[dictionary] (en,ru)
	                VALUES ('Connection test - OK'
		                ,'Проверка соединения - выполнено');
                INSERT INTO [AspectSKD].[skd].[dictionary] (en,ru)
	                VALUES ('Connection test with identification server successful for controller $%%$.'
		                ,'Проверка соединения между $%%$ и сервером идентификации выполнена успешно.');
                INSERT INTO [AspectSKD].[skd].[dictionary] (en,ru)
	                VALUES ('Connection test - NoResponse'
		                ,'Проверка соединения - нет ответа');
                INSERT INTO [AspectSKD].[skd].[dictionary] (en,ru)
	                VALUES ('No response from identification server for controller $%%$ connection test.'
		                ,'Нет ответа от сервера идентификации про проверке соединения с $%%$.');
                INSERT INTO [AspectSKD].[skd].[dictionary] (en,ru)
	                VALUES ('Connection test - NoConnection'
		                ,'Проверка соединения - нет соединения');
                INSERT INTO [AspectSKD].[skd].[dictionary] (en,ru)
	                VALUES ('No connection with identification server for controller $%%$.'
		                ,'Проверка соединения между $%%$ и сервером идентификации завершилась неудачно.');
            ");            
        }
    }
}
