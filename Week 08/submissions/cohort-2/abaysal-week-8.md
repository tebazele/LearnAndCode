# Alihan Baysal Week 8 Homework
I refactored your Selenium script by breaking it into modular classes to enhance readability, maintainability, and adherence to clean coding principles. The responsibilities of browser setup, navigation, and web element interactions were separated into distinct classes (BrowserManager, PageNavigator, and ActionPerformer). This makes the code more reusable, easier to test, and flexible for future changes, while the main script now serves as a high-level orchestrator of these tasks.

After Refactoring
1. BrowserManager Class: Handles browser setup and teardown.
``` python
from selenium import webdriver

class BrowserManager:
    def __init__(self):
        options = webdriver.ChromeOptions()
        options.add_argument("--ignore-ssl-errors=yes")
        options.add_argument("--ignore-certificate-errors")
        self.driver = webdriver.Remote(
            command_executor="http://localhost:4444/wd/hub",
            options=options
        )
        self.driver.maximize_window()

    def get_driver(self):
        return self.driver

    def close_browser(self):
        self.driver.close()
        self.driver.quit()
```
2. PageNavigator Class: Handles navigation to URLs and retrieving page content.
``` python
class PageNavigator:
    def __init__(self, driver):
        self.driver = driver

    def navigate_to_url(self, url):
        self.driver.get(url)
        return self.driver.page_source
```
3. ActionPerformer Class: Handles interactions with web elements.
``` python
from selenium.webdriver.common.by import By

class ActionPerformer:
    def __init__(self, driver):
        self.driver = driver

    def click_element(self, by, value):
        element = self.driver.find_element(by, value)
        element.click()

    def find_element_text(self, by, value):
        element = self.driver.find_element(by, value)
        return element.text
```
4. Main Script: Coordinates the above classes for specific tasks.
``` python
import time

if __name__ == "__main__":
    print("Test started")

    browser_manager = BrowserManager()
    driver = browser_manager.get_driver()

    try:
        navigator = PageNavigator(driver)
        url = "https://leetcode.com/problemset/"
        navigator.navigate_to_url(url)

        performer = ActionPerformer(driver)

        time.sleep(5)
        performer.click_element(By.ID, "_next")

        time.sleep(5)
        daily_question_selector = "[role='rowgroup'] div div.mx-2.flex.items-center.py-[11px] a"
        performer.click_element(By.CSS_SELECTOR, daily_question_selector)

        title_selector = "div.text-title-large a"
        body_selector = "div.elfjs"
        
        title_text = performer.find_element_text(By.CSS_SELECTOR, title_selector)
        body_text = performer.find_element_text(By.CSS_SELECTOR, body_selector)

        print(title_text)
        print(body_text)

    finally:
        browser_manager.close_browser()

    print("Test completed")
```