
# Concept


Desenvolva uma API que simula vários tipos dados para aplicações de frontend. A API deve usar Bogus para fazer simulação de entenidades e devolver no formato Json como retorno de um Post method.



Exemplo
```
https:\\simulaapi.bgsoftlab.net\users

request
{
      "generateRecrods": 1500
}
```

O exemplo acima gera 1500 entidades de usuário utilizando dados fake.


A API deve controlar o uso através de API keys emitidas para cada cliente.

A API deve disponibilizar para realização de teste, 100 requisições freemium por conta, depois disso deve cobrar por créditos de consumo.


A API deve escalar para mais entidades, utilizando diferentes controllers. Exemplo, podemos criar uma nova requisição Post para entidades de livros:

Exemplo
```
https:\\simulaapi.bgsoftlab.net\books

request
{
      "generateRecrods": 1500
}
```

Pontos importantes

- A API deve suportar várias linguagens para geração de conteúdo (POrtuguês, inglês e espanhol)
- A API deve suportar formatos numéricos diferentes para diferentes regiões (12.90 (en-us), 12,90(pt-br)) e múltiplas moedas U$12.90 , R$ 5667,90
- Para toda funcionalidade deverá haver testes que testam o código unitário.

## Stack

- Utilize .NET ASP NET v10, postgreSQL e redis para cache.

