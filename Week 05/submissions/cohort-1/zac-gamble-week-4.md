I recently wrote an input validation function that would evaluate the first three chars of the submitted string value, which make up a user id "prefix". This then determines which insurance category they belong to.

I finished my initial implementation and raised a merge request. At that point Jon, a more senior engineer at Blue Cross, started a discussion thread on my MR. He asked how I was handling a possible null or undefined input. I was so focused on getting a working fix deployed I hadn't considered it...

I was happy to get back to the code and added a check for !id input and also handled popping a notification for better user experience in that event. I then reached back out to him for another look and he was satisfied with my changes and approved the MR.

It is an obvious oversight looking back, but highlights some of the benefits to code reviews:

1: Objective analysis from a fresh perspective.

2: Learning from others more efficient, secure, and simple solutions to common problems.

3: Pointing out possible bugs or poor user experience introduced to the code and ideally a better approach.

4: Builds trust and improved team dynamic when critique is taken with a positive attitude.

