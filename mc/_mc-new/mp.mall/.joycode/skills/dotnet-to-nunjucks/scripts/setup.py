#!/usr/bin/env python3
"""
Setup script for dotnet-to-nunjucks skill
"""

from setuptools import setup, find_packages

setup(
    name='dotnet-to-nunjucks',
    version='1.0.0',
    description='将.NET MVC项目转换为前后端分离的Nunjucks模板的工具',
    packages=find_packages(),
    python_requires='>=3.6',
    entry_points={
        'console_scripts': [
            'dotnet-njk-init=scripts.init_project:main',
        ],
    },
    classifiers=[
        'Development Status :: 4 - Beta',
        'Intended Audience :: Developers',
        'License :: OSI Approved :: MIT License',
        'Programming Language :: Python :: 3',
        'Programming Language :: Python :: 3.6',
        'Programming Language :: Python :: 3.7',
        'Programming Language :: Python :: 3.8',
        'Programming Language :: Python :: 3.9',
        'Programming Language :: Python :: 3.10',
    ],
)