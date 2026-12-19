# Bonsai.Prefect

`Bonsai.Prefect` is the tool the Bonsai Foundation uses to check that its repositories follow a common layout, in which every package shared with the community is built, tested, released, and documented. It reports every place where a repository departs from the layout, and fixes most of them automatically.

## How to Use

Install the tool in the tool manifest of a repository, and run it from the repository folder:

```
dotnet tool install Bonsai.Prefect
dotnet bonsai.prefect . --template bonsai
```

## Additional Documentation

For additional documentation, refer to the [official Bonsai.Prefect documentation](https://bonsai-rx.org/prefect).

## Feedback & Contributing

`Bonsai.Prefect` is released as open source under the [MIT license](https://licenses.nuget.org/MIT). Bug reports and contributions are welcome at [the GitHub repository](https://github.com/bonsai-rx/prefect).