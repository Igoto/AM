Feature: Feature2

A short summary of the feature

@essential
Scenario: AMcom Test 2
	Given user navigates to url "https://imagens.amcom.com.br/HTML/testeQA_1_1.html"
	When selects <color>
	Then validates if color was selected
Examples:
| color    |
| Azul     |
| Amarelo  |
| Vermelho |
