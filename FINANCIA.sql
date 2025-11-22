--DROP DATABASE financeiro

CREATE DATABASE financeiro

GO
use financeiro
go

create login usuario2 with password='senha';
create user usuario2 from login usuario2;

exec sp_addrolemember 'DB_DATAREADER', 'usuario2';
exec sp_addrolemember 'DB_DATAWRITER', 'usuario2';

create table lancamentos
(
	id integer primary key identity,
	descricao varchar(50) not null,
	valor numeric(10,2) NOT NULL,
	dataLanc DATE NOT NULL,
	tipo VARCHAR(50) NOT NULL
)