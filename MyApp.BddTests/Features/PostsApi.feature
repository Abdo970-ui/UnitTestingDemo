@api
Feature: Posts API
  As an API consumer
  I want to read posts
  So that I can show them to users

  Scenario: Get an existing post
    When I request the post with id 1
    Then the response status should be 200
    And the post title should be "First post"

  Scenario: Get a post that does not exist
    When I request the post with id 999
    Then the response status should be 404
  Scenario: Create a post
    When I create a post with title "My title"
    Then the response status should be 201
    And the post title should be "My title"