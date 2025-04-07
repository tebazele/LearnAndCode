
# Alihan Baysal Week 9 Systems Assignment

## Project Overview

This project fetches the daily LeetCode question and sends it to a Microsoft Teams channel via a webhook, demonstrating modular system design and technical excellence.

## Refactoring Changes

### Issues with Original Implementation:
- All functionality was in a single function.
- Hard-coded values and no error handling.
- Limited modularity.

### Refactored Implementation:
The code was refactored to improve modularity, maintainability, and clarity:

- **LeetCodeService**: Fetches daily question from LeetCode.
- **AdaptiveCardBuilder**: Builds an Adaptive Card payload.
- **NotificationService**: Sends the Adaptive Card to Teams via a webhook.

### Code:
```javascript
// config.js
export const CONFIG = {
  LEETCODE_URL: 'https://leetcode.com/problemset/',
  WEBHOOK_URL: 'https://prod-05.centralindia.logic.azure.com/...'
};

// leetcodeService.js
export class LeetCodeService {
  async fetchDailyQuestion(page) {
    try {
      await page.goto(CONFIG.LEETCODE_URL);
      await page.waitForSelector('text=Top Interview 150', { state: 'visible' });
      await page.locator('svg.cursor-pointer').first().click();
      await page.waitForSelector('text=Daily Question', { state: 'visible' });
      
      const title = await page.locator('div.text-title-large a').textContent();
      const difficulty = await page.locator('div.relative.inline-flex').first().textContent();
      const body = await page.locator('div.elfjS').first().textContent();
      
      return {
        title: title?.trim(),
        difficulty: difficulty?.trim(),
        body: body?.trim(),
        url: page.url()
      };
    } catch (error) {
      throw new Error('Failed to retrieve daily question from LeetCode');
    }
  }
}

// cardBuilder.js
export class AdaptiveCardBuilder {
  buildQuestionCard(questionDetails) {
    return {
      text: "New Daily Question of the Day!",
      attachments: [
        {
          "contentType": "application/vnd.microsoft.card.adaptive",
          "content": {
            "$schema": "http://adaptivecards.io/schemas/adaptive-card.json",
            "type": "AdaptiveCard",
            "version": "1.3",
            "body": [
              { "type": "TextBlock", "text": "🧐 **Question of the Day**", "weight": "bolder", "size": "extraLarge", "color": "accent" },
              { "type": "TextBlock", "text": `${questionDetails.title}`, "wrap": true, "size": "extraLarge", "weight": "bolder", "color": "good" },
              { "type": "TextBlock", "text": `**Difficulty**: ${questionDetails.difficulty}`, "wrap": true, "size": "large", "weight": "default" },
              { "type": "TextBlock", "text": `${questionDetails.body}`, "wrap": true, "size": "large", "weight": "default" },
              { "type": "TextBlock", "text": "Please discuss your thoughts and solutions below! 👇", "wrap": true, "size": "large", "weight": "bolder", "color": "accent" }
            ],
            "actions": [{ "type": "Action.OpenUrl", "title": "Go to Daily Question", "url": questionDetails.url }]
          }
        }
      ]
    };
  }
}

// notificationService.js
import axios from 'axios';
import { CONFIG } from './config';

export class NotificationService {
  async sendNotification(payload) {
    try {
      await axios.post(CONFIG.WEBHOOK_URL, payload);
    } catch (error) {
      throw new Error('Failed to send notification');
    }
  }
}

// dailyQuestion.spec.js
import { test } from '@playwright/test';
import { LeetCodeService } from './leetcodeService';
import { AdaptiveCardBuilder } from './cardBuilder';
import { NotificationService } from './notificationService';

test('Send Daily Question', async ({ page }) => {
  const leetCodeService = new LeetCodeService();
  const cardBuilder = new AdaptiveCardBuilder();
  const notificationService = new NotificationService();
  
  try {
    const questionDetails = await leetCodeService.fetchDailyQuestion(page);
    const adaptiveCardPayload = cardBuilder.buildQuestionCard(questionDetails);
    await notificationService.sendNotification(adaptiveCardPayload);
  } catch (error) {
    test.fail();
  }
});
```

## Refactoring Rationale

1. **Separation of Concerns**: Divided the functionality into service classes with clear responsibilities.
2. **Extracted Configuration**: Moved URLs and config values into a separate file.
3. **Error Handling**: Added `try/catch` blocks at each service layer.
4. **Single Responsibility**: Each service and class has a clear, focused task.

## Benefits of the Refactor

- **Better Testability**: Each service is independently testable.
- **Easier Maintenance**: Changes are isolated to specific components.
- **Clearer Structure**: Code is easier to read and extend.
- **Improved Error Handling**: Each layer has dedicated error handling.

## Quality Manifesto Alignment

This refactor improves the system's maintainability and readability, adhering to clean code principles and modular design, ensuring future scalability and robustness.