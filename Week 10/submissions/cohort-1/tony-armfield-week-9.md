# **Week 9: SOLID Principles**

## **Table of Contents**

- **[Single Responsibility Principle](#single-responsibility-principle)**
- **[Open Closed Principle](#open-closed-principle)**
- **[Liskov Substitution Principle](#liskov-substitution-principle)**
- **[Interface Segregation Principle](#interface-segregation-principle)**
- **[Dependency Inversion Principle](#dependency-inversion-principle)**

## **Single Responsibility Principle**

**Before:**

```cs
class Employee implements UserInterface
{
    ...
    /**
     * @codeCoverageIgnore
     * @return bool
     */
    public function isFederalLeader()
    {
        return $this->federalLeader;
    }

    /**
     * @codeCoverageIgnore
     * @return bool
     */
    public function isPdLeader()
    {
        return $this->pdLeader;
    }

    /**
     * @codeCoverageIgnore
     * @return bool
     */
    public function isPrincipalOfficer()
    {
        return $this->principalOfficer;
    }

    /**
     * @codeCoverageIgnore
     * @return string
     */
    public function getStatus()
    {
        return $this->status;
    }
    ...
}

```

**After:**

I'm not really sure how I could change this as I don't know the code well enough. However, with over 500 lines of code for a single class, and so many functions, I think this can be improved upon. It was so large I didn't want to include all of the code here (hence the ellipses).

## **Open Closed Principle**

**A good example**

```cs
class ReportType extends AbstractType
{
    public function buildForm(FormBuilderInterface $builder, array $options)
    {
        $builder
            ->add(
                'availability',
                ChoiceType::class,
                [
                    'choices' => array_flip(Report::AVAILABILITIES),
                ]
            )
            ->add(
                'tasks',
                CollectionType::class,
                [
                    'entry_type' => TaskType::class,
                    'allow_add' => true,
                    'allow_delete' => true,
                ]
            )
            ->add('transactionId', TextType::class, ['mapped' => false]);
    }

    /**
     * {@inheritdoc}
     * @throws AccessException
     */
    public function configureOptions(OptionsResolver $resolver)
    {
        $resolver->setDefaults(
            [
                'data_class' => ReportFormData::class,
                'csrf_protection' => false,
            ]
        );
    }
}

```
I feel like this is a good example of the OCP because instead of having one class for building a form and adding the configureOptions function within that class, we have a ReportType that then takes those two in and there's no need to change the ReportType class when something within configureOptions is changed.

## **Liskov Substitution Principle**
I wasn't able to find an example of the Liskov Substitution Principle in our code. I'm sure there must be examples, but I don't know the codebase well enough.

## **Interface Segregation Principle**

**Bad Example**

```cs
class Employee implements UserInterface
{
    ...
    /**
     * @codeCoverageIgnore
     * @return bool
     */
    public function isFederalLeader()
    {
        return $this->federalLeader;
    }

    /**
     * @codeCoverageIgnore
     * @return bool
     */
    public function isPdLeader()
    {
        return $this->pdLeader;
    }

    /**
     * @codeCoverageIgnore
     * @return bool
     */
    public function isPrincipalOfficer()
    {
        return $this->principalOfficer;
    }

    /**
     * @codeCoverageIgnore
     * @return string
     */
    public function getStatus()
    {
        return $this->status;
    }
    ...
}

```
This is another instance where I wouldn't know how to change this since I'm not familiar enough with the codebase, but it seems like there are way too many functions being required of the employee class simply because it implements the UserInterface. Maybe there's no need to get a status.

## **Dependency Inversion Principle**

I'm not understanding the difference between this and the OCP. It seems like the examples given in the various resources all have the same concepts between them: depend on abstraction instead of functions/classes. Because of my confusion, I'm going to point back to my example on OCP.