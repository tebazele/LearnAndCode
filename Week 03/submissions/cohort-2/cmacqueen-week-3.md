# Week 3 Assignment

For this week's assignment, I am using my personal project instead of my test automation code that I use for work. On the partner side, their policy is that people should not use AI due to security considerations while they determine what policy needs to be in place around it (Since BCI is in health insurance, they are big on both security/data protection and bureaucracy). I also want to relearn some skills in the frontend space that have gotten pretty rusty, and this seemed like a good place to do it.

This personal project is a pretty light angular app for making cards for an old star wars trading card game that my brother and I play. It consists of a form with fields that corespond to the information needed to build a card, and the card itself which displays and formats everything in the same way that the real cards are formatted. The eventual goal would be enable converting these into a printable format, but that is a ways off right now (although if the AI stuff continues to play out, maybe not as far off as I thought).

## Finishing the Form

My first step starting this weekends work was to finish the form so that all of the information on the card was editable. This was pretty easy since I had done several fields already. However, it had been some time since I had worked on the project, so I used ChatGPT for a refresher on some things that I had forgotten. Since this was all simple searches/prompts, I don't feel like it was much more efficient than google/stackoverflow. However, what I can see as coming in handy for more complex searches is that it remembers and builds context between searches/prompts and could be easier to refine towards what you need to get. I've had some recent times on my work project where I need to figure out how to get to some data, and it can hard to get to the specific syntax that I need to learn to build the query that I need.

## Styling the Form with Copilot

This is where the fun began - at this point I had a card image that was displaying well, and a completely raw and unstyled HTML form that was updating the card image. In the past, my plan had been to simply leave the form unstyled - I dislike working with CSS, I don't really care about presentation, and I'm only building this for me and maybe a couple friends. However, I figured I'd make AI do it instead of leaving it vanilla - its a win/win: I don't have to write CSS, and the form could look less ancient. Setting this up, I selected the html component and the css file for copilot to edit.

My first prompt was for copilot to style the form, and to leave the card untouched. I specified both the form and the card by giving the id of the html elements that wrap those two items. This came out pretty good for my (admittedly low) standards when it comes to presentation.

To make things even better, my second prompt was to convert the page to dark mode. And then a third prompt to move the card image into a second column beside the form, instead of below the form. Both of these also played out very well. And, most importantly, it obeyed the instruction to leave the card div alone.

The final piece I had copilot do was to add a a field to the form that I had missed - a text input that specifies the file path to the image that should be included in the card (of course, simply specifying a file path is not a great way to pick an image, and would not work if the app was actually running on a server - but that's a different issue). Copilot was able to add the input and link it through to the card in the same manner that I had been doing for the other elements. It even matched the naming schemes that I had used on the other elements and functions.

## Expanding Towards the Backend with Perplexity

For the final tool I wanted to experiment with perplexity for doing some additional research. At some point I will likely want to build an API/database for storing cards and retrieving them to be edited. My work here was pretty high-level and focused on getting started on building an API. Perplexity did a good job of summarizing how to get started here (I did specify that I wanted to build it in C#). I also appreciate that perplexity listed sources and additional tutorials - when I am ready to get more serious about this front in my project, I will certainly be coming back.