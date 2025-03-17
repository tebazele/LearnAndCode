# Examples of your prompts and how you used them in development tasks
    The prompt I provided was 'Refactore this stored procedure' and then I provided
    different models with the exact same prompt to compare their answers. Once they
    provided the answer I then spefcified what I meant by refactor and asked them
    to repeat the refactoring, but only the things I asked them to

# A comparison of the AI tools you experimented with
    I first used ChatGPT-4o and it responded with some changes that weren't really
    helpful at all. Essentailly it couldn't understand the code all that well and
    the procedure is updateing two seperate types of data (Certiifed or Classified)
    into the same table and it assumed that I wanted to only do one update statement
    and the second one was redundant. It also changed a lot of formatting in an
    unflattering way.

    I used the exact same prompt with Perplexity and it provided me with a 
    genuinly well refactored stored procedure, and it even introduced the use of a
    transaction and some error handling capabilites. It didn't cahnge any of the
    functionality of the code. I was pretty impressed.

    I then used a Community Trained version of ChatGPT called MQL5 Coder and this
    version performed much better than the 4o but still didn't live up to Perplexity.

# Explanations of your prompt design choices and their effectiveness
    My prompt design was really more aimed at comparing the models originally, but 
    once I prompted with more specification and specified exactly waht I wanted and
    exactly how I expected the model to perform it, they all performed well.

    I found that giving it a call to action verb at the beginning really helped.
    'Write a refactored version...' or 'Refactor' were my go-tos. Then specifying
    what and how I wanted to be refactored, wehther that was transactions or other
    error handlign really helped me get the results that I was looking for from 
    each model.

# A summary of how AI tools impacted your development process

    I pretty frequently use AI for quick research on how to do a specific use
    niche query, but I have never thought to use it for refactoring. I will be
    using it more often now once I have finctionality down to gather ideas for 
    optimization or refining what I have built!