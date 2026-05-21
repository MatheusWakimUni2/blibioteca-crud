
CREATE DATABASE BibliotecaDB;
GO

USE BibliotecaDB;

CREATE TABLE Categoria (
    Id INT PRIMARY KEY IDENTITY,
    Nome VARCHAR(100)
);

CREATE TABLE Autor (
    Id INT PRIMARY KEY IDENTITY,
    Nome VARCHAR(100)
);

CREATE TABLE Livro (
    Id INT PRIMARY KEY IDENTITY,
    Titulo VARCHAR(100),
    CategoriaId INT,
    AutorId INT,
    FOREIGN KEY (CategoriaId) REFERENCES Categoria(Id),
    FOREIGN KEY (AutorId) REFERENCES Autor(Id)
);

CREATE TABLE Usuario (
    Id INT PRIMARY KEY IDENTITY,
    Nome VARCHAR(100)
);

CREATE TABLE Emprestimo (
    Id INT PRIMARY KEY IDENTITY,
    LivroId INT,
    UsuarioId INT,
    DataEmprestimo DATE,
    FOREIGN KEY (LivroId) REFERENCES Livro(Id),
    FOREIGN KEY (UsuarioId) REFERENCES Usuario(Id)
);
