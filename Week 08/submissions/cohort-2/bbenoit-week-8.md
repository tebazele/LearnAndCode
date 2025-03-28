# Code Example

```
<?php

class DFM_Single_Agency_Page{

    public static function display_page($agency_info, $titles)
    {
        if (isset($_POST['action']) && $_POST['action'] === 'retireAgency') {
            $result = DFM_Agency_Controller::handle_agency_retirement($agency_info);
            ?>
            <script type="text/javascript">
                window.location.href = "<?php echo admin_url('admin.php?page=agency-table'); ?>";
            </script>
            <?php
        }

        $id = $agency_info[0]['id'];
        $url = add_query_arg(
            array(
                'page' => 'create-agency-page',
                'action' => 'edit',
                'id'   => $id,
            ),
            admin_url('admin.php')
        );
        $title_form_url = add_query_arg(
            array(
                'page' => 'title-creation-form-page',
                'agency' => $id
            ),
            admin_url('admin.php')
        );


        ob_start();
        ?>
            <h1> Agency Name </h1>
            <h2> <?php echo $agency_info[0]['prefix'] . $agency_info[0]['name'] ?></h2>
            <h2> <?php echo $agency_info[0]['is_active'] ? 'Inactive' : 'Active' ?> </h2>
            <h1> Agency IDAPA Number </h1>
            <h2> <?php echo $agency_info[0]['idapa'] ?> </h2>

            <h1> Agency Contact </h1>
            <h2> <?php echo $agency_info[0]['contact_person'] ?> </h2>
            <h2> <?php echo $agency_info[0]['contact_number'] ?> </h2>
            <h2> <?php echo $agency_info[0]['contact_website'] ?> </h2>

            <h1> Title(s) within Agency </h1>
            <h2> 
                <?php 
                    if(!empty($titles)){
                        foreach ($titles as $title)
                        {
                            $title_page_url = add_query_arg(
                                array(
                                    'page' => 'single-title-page',
                                    'id'   => $title['id'],
                                ),
                                admin_url('admin.php')
                            );

                            echo '<a href="' . $title_page_url . '">' . $title['name'] . '</a><br>';
                        }
                    } 
                ?> 
            </h2>

            <button onclick="location.href='<?php echo esc_url($title_form_url); ?>';">Add Title</button>

            <?php

            ?>
            <button onclick="location.href='<?php echo esc_url($url); ?>';">Edit Agency</button>
            <form method="POST">
                <button type="submit" name="action" value="retireAgency">Retire Agency</button>
            </form> 
        <?php
        return ob_get_clean();
    }
}
```

# Reflection

While ignoring the 'bad practice' of my variable names (and perhaps even more), my code above is my final product. Originally, I had a lot of functionality in this class that I ultimately wanted to downsize. The book isn't inherently against long classes but favors single use classes. I have this object 'Agency' that I was going to build an 'Agency View' class that basically managed all of the views for the agency model. This would include views like forms, tables, single view page... All of the pages where usual CRUD functions for the Agency may be. This got it very long - originally I saw this as a class that 'displayed pages related to Agency' but later I took to the perspective that it 'displayed agency new form, displayed agency table, displayed single agency, displayed agency edit forms.' Afterwards, I now have a unique class that handles each page independently from each other. I do like this approach a lot better. It actually resembles more react. have a function that returns my html while I can have functions that handle events/functions. And with the eventual addition to ajax to the project it will basically be the same with Reacts callback system. Each page has its own class/file, The controller is still handling all of the cases around Agency, but I find that more readable since that class' who intention is to be a middle man for the view and model. 