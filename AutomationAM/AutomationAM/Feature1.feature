Feature: Feature1

A short summary of the feature

@essential
Scenario: AMcom Test 1
	Given user navigates to url "https://imagens.amcom.com.br/HTML/testeQA_1_1.html"
	When fill <nome>, <sobrenome> e <telefone>
	Then clicks in send button
Examples:
| nome | sobrenome | telefone |
| Igor | Borges    | 98488999 |
