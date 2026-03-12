CREATE DATABASE SistemaEventos;
GO

USE SistemaEventos;
GO


-- TABELA PARTICIPANTE

CREATE TABLE Participante (
    ParticipanteID INT IDENTITY(1,1) PRIMARY KEY,
    Nome VARCHAR(30) NOT NULL,
    Email VARCHAR(150) NOT NULL UNIQUE
);
GO

-- TABELA PALESTRANTE

CREATE TABLE Palestrante (
    PalestranteID INT IDENTITY(1,1) PRIMARY KEY,
    Nome VARCHAR(30) NOT NULL,
    Especialidade VARCHAR(20)
);
GO

-- TABELA EVENTO

CREATE TABLE Evento (
    EventoID INT IDENTITY(1,1) PRIMARY KEY,
    Nome VARCHAR(30) NOT NULL,
    Data DATE NOT NULL,
    Local NVARCHAR(45) NOT NULL
);
GO

-- TABELA INSCRICAO

CREATE TABLE Inscricao (
    InscricaoID INT IDENTITY(1,1) PRIMARY KEY,
    IdParticipante INT NOT NULL,
    IdEvento INT NOT NULL,

    CONSTRAINT FK_Inscricao_Participante
        FOREIGN KEY (IdParticipante)
        REFERENCES Participante(ParticipanteID),

    CONSTRAINT FK_Inscricao_Evento
        FOREIGN KEY (IdEvento)
        REFERENCES Evento(EventoID),

    CONSTRAINT UQ_Inscricao UNIQUE (IdParticipante, IdEvento)
);
GO

-- TABELA PALESTRANTE EVENTO

CREATE TABLE PalestranteEvento (
    PalestranteID INT NOT NULL,
    EventoID INT NOT NULL,

    PRIMARY KEY (PalestranteID, EventoID),

    CONSTRAINT FK_PalestranteEvento_Palestrante
        FOREIGN KEY (PalestranteID)
        REFERENCES Palestrante(PalestranteID),

    CONSTRAINT FK_PalestranteEvento_Evento
        FOREIGN KEY (EventoID)
        REFERENCES Evento(EventoID)
);
GO

-- TABELA LOG ALTERACAO EVENTO

CREATE TABLE Log_AlteracaoEvento (
    LogAlteracaoEvento INT IDENTITY(1,1) PRIMARY KEY,
    IdEvento INT NOT NULL,
    LocalAnterior VARCHAR(45),
    DataAnterior DATE,

    CONSTRAINT FK_LogEvento_Evento
        FOREIGN KEY (IdEvento)
        REFERENCES Evento(EventoID)
);
GO

--Inserts

INSERT INTO Participante (Nome, Email) VALUES
('Carlos Silva', 'carlos@email.com'),
('Ana Oliveira', 'ana@email.com'),
('Lucas Santos', 'lucas@email.com'),
('Mariana Costa', 'mariana@email.com'),
('João Pereira', 'joao@email.com');
GO

INSERT INTO Palestrante (Nome, Especialidade) VALUES
('Fernanda Lima', 'Tecnologia'),
('Roberto Alves', 'Inovação'),
('Juliana Rocha', 'Empreendedorismo');
GO

INSERT INTO Evento (Nome, Data, Local) VALUES
('Tech Summit', '2026-06-10', 'Rua do Seu Zé 900'),
('Semana da Inovação', '2026-07-15', 'Auditório B'),
('Workshop Startups', '2026-08-20', 'Sala 101');
GO

INSERT INTO Inscricao (IdParticipante, IdEvento) VALUES
(1,1),
(2,1),
(3,2),
(4,2),
(5,3),
(1,3);
GO

INSERT INTO PalestranteEvento (PalestranteID, EventoID) VALUES
(1,1),
(2,1),
(2,2),
(3,3);
GO


--Trigger de log
CREATE TRIGGER TR_LogAlteracaoEvento
ON Evento
AFTER UPDATE
AS
BEGIN

INSERT INTO Log_AlteracaoEvento (IdEvento, LocalAnterior, DataAnterior)

SELECT
    d.EventoID,
    d.Local,
    d.Data
FROM deleted d
JOIN inserted i
ON d.EventoID = i.EventoID
WHERE
    d.Local <> i.Local
    OR d.Data <> i.Data;

END;
GO