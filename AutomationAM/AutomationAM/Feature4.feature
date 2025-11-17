Feature: Feature4

A short summary of the feature

@tag1

Scenario: AMcom Test 1
	Given user navigates to url "https://wordpress.com/log-in"
	When fill "igor.borges@abobrinha.com"
	Then clicks in continue button
	Then validate if user not exists