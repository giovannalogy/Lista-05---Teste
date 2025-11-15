# 📘 README — Atividade de Testes Unitários e Cobertura

## 🧪 Sobre a Atividade

Este repositório corresponde a uma atividade prática da **Pós-graduação em Engenharia de Software**, na disciplina **Planejamento e Gestão de Testes de Software**.  

O objetivo é aplicar técnicas de teste de software por meio do uso de **testes unitários**, **particionamento de equivalência** e **análise de cobertura de código**.

O professor forneceu um sistema simples chamado *Identifier*, originalmente implementado em **Java**, e como parte da atividade este sistema foi **traduzido e reimplementado em C#**, utilizando o **Visual Studio Code** como IDE.

---

## 🧩 Descrição do Sistema: Identifier

O sistema **Identifier** verifica se uma string representa um identificador válido conforme as regras:

- Deve começar com uma letra.
- Deve ter no máximo 5 caracteres.
- Os demais caracteres podem ser letras ou números.
- Caracteres especiais não são permitidos.

A implementação em C# foi feita para fins didáticos e contém um *bug proposital*, permitindo observar como isso impacta a cobertura de testes.

---

## 🧪 Testes Unitários

Foram desenvolvidos **10 casos de teste**, utilizando o framework **xUnit**, cobrindo:

- Casos válidos  
- Casos inválidos  
- Testes de limite  
- Testes de particionamento de equivalência  
- Teste de entrada nula  
- Teste que evidencia o bug existente  

Os testes foram desenvolvidos seguindo a abordagem de **TDD (Test-Driven Development)**.

---

## 📊 Relatório de Cobertura

A cobertura foi gerada utilizando:

- **coverlet.collector**
- **Microsoft.NET.Test.Sdk**
- **ReportGenerator**

Resultados obtidos:

- **100% de cobertura de linhas**
- **96% de cobertura de branches** (devido ao bug existente)

O relatório completo encontra-se na pasta `coverage-report`.

---

## 🛠 Tecnologias Utilizadas

- C# (.NET 6)
- Visual Studio Code  
- xUnit  
- Coverlet  
- ReportGenerator  

---


