/*
DROP DATABASE IF EXISTS demaria;

CREATE DATABASE demaria
    WITH
    OWNER = postgres
    ENCODING = 'UTF8'
    LC_COLLATE = 'Portuguese_Brazil.1252'
    LC_CTYPE = 'Portuguese_Brazil.1252'
    LOCALE_PROVIDER = 'libc'
    TABLESPACE = pg_default
    CONNECTION LIMIT = -1
    IS_TEMPLATE = False;
*/

DROP TABLE IF EXISTS itens_ordens_servico;
DROP TABLE IF EXISTS ordens_servico;
DROP TABLE IF EXISTS servicos;
DROP TABLE IF EXISTS clientes;
DROP TABLE IF EXISTS historicos;

CREATE TABLE clientes
(
	cliente_id SERIAL NOT NULL,
	nome VARCHAR(100) NOT NULL,
	documento VARCHAR(14) NOT NULL,
	tipo CHAR(1) NOT NULL,
	email VARCHAR(60) NOT NULL,
	telefone VARCHAR(20) NOT NULL,
	data_cadastro TIMESTAMP NOT NULL,
	ativo BOOLEAN NOT NULL,
	CONSTRAINT pk_clientes PRIMARY KEY (cliente_id),
	CONSTRAINT uq_clientes_documento UNIQUE (documento),
	CONSTRAINT ck_clientes_tipo CHECK (tipo IN ('F', 'J'))
);

CREATE TABLE servicos
(
	servico_id SERIAL NOT NULL,
	nome VARCHAR(100) NOT NULL,
	valor_base DECIMAL NOT NULL,
	percentual_imposto DECIMAL NOT NULL,
	ativo BOOLEAN NOT NULL,
	CONSTRAINT pk_servicos PRIMARY KEY (servico_id),
	CONSTRAINT ck_servicos_percentual_imposto CHECK (percentual_imposto BETWEEN 0 AND 100)
);

CREATE TABLE ordens_servico
(
	ordem_servico_id SERIAL NOT NULL,
	cliente_id INT NOT NULL,
	data_abertura TIMESTAMP NOT NULL,
	data_conclusao TIMESTAMP,
	status SMALLINT,
	observacao VARCHAR(100),
	valor_total DECIMAL NOT NULL,
	versao INT NOT NULL,
	CONSTRAINT pk_ordens_servico PRIMARY KEY (ordem_servico_id),
	CONSTRAINT fk_ordens_servico_clientes FOREIGN KEY (cliente_id) REFERENCES clientes (cliente_id)
);

CREATE INDEX ix_ordens_servico_cliente_id ON ordens_servico (cliente_id);
CREATE INDEX ix_ordens_servico_data_abertura ON ordens_servico (data_abertura);
CREATE INDEX ix_ordens_servico_status ON ordens_servico (status);

CREATE TABLE itens_ordens_servico
(
	item_ordem_servico_id SERIAL NOT NULL,
	ordem_servico_id INT NOT NULL,
	servico_id INT NOT NULL,
	quantidade INT NOT NULL,
	valor_unitario DECIMAL NOT NULL,
	percentual_imposto_aplicado DECIMAL NOT NULL,
	valor_total_item DECIMAL NOT NULL,
	CONSTRAINT pk_itens_ordens_servico PRIMARY KEY (item_ordem_servico_id),
	CONSTRAINT fk_itens_ordens_servico_ordens_servico FOREIGN KEY (ordem_servico_id) REFERENCES ordens_servico (ordem_servico_id),
	CONSTRAINT fk_itens_ordens_servico_servicos FOREIGN KEY (servico_id) REFERENCES servicos (servico_id)
);

CREATE TABLE historicos
(
	historico_id SERIAL NOT NULL,
	entidade VARCHAR(30) NOT NULL,
	registro_id INT NOT NULL,
	operacao CHAR(6) NOT NULL,
	data_hora TIMESTAMP NOT NULL,
	usuario_id INT NOT NULL,
	estado VARCHAR(1000) NOT NULL
);
